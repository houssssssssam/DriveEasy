using System.Data;
using DriveEasy.Web.Data;
using DriveEasy.Web.Models;
using DriveEasy.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace DriveEasy.Web.Services;

public class ReservationService
{
    // Pénalité de retard : 1,5 × le prix journalier par jour de retard
    public const decimal PenaltyRate = 1.5m;

    private readonly ApplicationDbContext _db;

    public ReservationService(ApplicationDbContext db) => _db = db;

    /// <summary>
    /// Règle métier centrale : une voiture est disponible si aucune réservation active
    /// (en attente, confirmée ou en cours) ne chevauche la période demandée.
    /// Deux périodes se chevauchent si : début < fin existante ET fin > début existant.
    /// </summary>
    public async Task<bool> IsCarAvailableAsync(int carId, DateTime start, DateTime end, int? excludeReservationId = null)
    {
        var excludeId = excludeReservationId ?? 0;
        return !await _db.Reservations.AnyAsync(r =>
            r.CarId == carId &&
            r.Id != excludeId &&
            (r.Status == ReservationStatus.Pending ||
             r.Status == ReservationStatus.Confirmed ||
             r.Status == ReservationStatus.InProgress) &&
            start < r.EndDate && end > r.StartDate);
    }

    /// <summary>
    /// Vérifie la disponibilité et enregistre la réservation dans une même transaction.
    /// La ligne de la voiture est verrouillée (FOR UPDATE) : si deux clients réservent la même
    /// voiture en même temps, le second attend la fin du premier avant de vérifier.
    /// Retourne false si la voiture n'est plus disponible.
    /// </summary>
    public async Task<bool> TryCreateAsync(Reservation reservation)
    {
        // ReadCommitted : après l'attente du verrou, on voit la réservation du client précédent
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);

        var locked = await _db.Cars
            .FromSql($"SELECT * FROM Cars WHERE Id = {reservation.CarId} FOR UPDATE")
            .AsNoTracking()
            .ToListAsync();

        // Sans commit, la transaction est annulée à la sortie de la méthode
        if (!locked.Any(c => c.IsActive)) return false;
        if (!await IsCarAvailableAsync(reservation.CarId, reservation.StartDate, reservation.EndDate)) return false;

        _db.Reservations.Add(reservation);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }

    /// <summary>Voitures actives libres sur toute la période.</summary>
    public IQueryable<Car> AvailableCars(DateTime start, DateTime end) =>
        _db.Cars.Where(c => c.IsActive && !c.Reservations.Any(r =>
            (r.Status == ReservationStatus.Pending ||
             r.Status == ReservationStatus.Confirmed ||
             r.Status == ReservationStatus.InProgress) &&
            start < r.EndDate && end > r.StartDate));

    public Task<int> CountPendingAsync() =>
        _db.Reservations.CountAsync(r => r.Status == ReservationStatus.Pending);

    public static decimal ComputeTotal(DateTime start, DateTime end, decimal pricePerDay) =>
        Math.Max(1, (end.Date - start.Date).Days) * pricePerDay;

    public static decimal? ComputePenalty(DateTime plannedEnd, DateTime actualReturn, decimal pricePerDay)
    {
        var lateDays = (actualReturn.Date - plannedEnd.Date).Days;
        return lateDays > 0 ? lateDays * pricePerDay * PenaltyRate : null;
    }
}
