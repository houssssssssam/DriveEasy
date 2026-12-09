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

    /// <summary>Voitures actives libres sur toute la période.</summary>
    public IQueryable<Car> AvailableCars(DateTime start, DateTime end) =>
        _db.Cars.Where(c => c.IsActive && !c.Reservations.Any(r =>
            (r.Status == ReservationStatus.Pending ||
             r.Status == ReservationStatus.Confirmed ||
             r.Status == ReservationStatus.InProgress) &&
            start < r.EndDate && end > r.StartDate));

    public static decimal ComputeTotal(DateTime start, DateTime end, decimal pricePerDay) =>
        Math.Max(1, (end.Date - start.Date).Days) * pricePerDay;

    public static decimal? ComputePenalty(DateTime plannedEnd, DateTime actualReturn, decimal pricePerDay)
    {
        var lateDays = (actualReturn.Date - plannedEnd.Date).Days;
        return lateDays > 0 ? lateDays * pricePerDay * PenaltyRate : null;
    }
}
