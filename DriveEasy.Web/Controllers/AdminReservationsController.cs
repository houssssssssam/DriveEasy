using DriveEasy.Web.Data;
using DriveEasy.Web.Models.Enums;
using DriveEasy.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveEasy.Web.Controllers;

[Authorize(Roles = DbSeeder.AdminRole)]
public class AdminReservationsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ReservationService _reservations;

    public AdminReservationsController(ApplicationDbContext db, ReservationService reservations)
    {
        _db = db;
        _reservations = reservations;
    }

    public async Task<IActionResult> Index(ReservationStatus? status)
    {
        var query = _db.Reservations.Include(r => r.Car).Include(r => r.User).AsQueryable();
        if (status.HasValue) query = query.Where(r => r.Status == status);

        ViewBag.Status = status;
        var list = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
        return View(list);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var r = await _db.Reservations.FindAsync(id);
        if (r == null) return NotFound();
        if (r.Status != ReservationStatus.Pending) return BadRequest();

        // Double vérification au moment de valider
        if (!await _reservations.IsCarAvailableAsync(r.CarId, r.StartDate, r.EndDate, r.Id))
        {
            TempData["Error"] = $"Réservation #{r.Id} : la voiture n'est plus disponible sur ces dates.";
            return RedirectToAction(nameof(Index));
        }

        r.Status = ReservationStatus.Confirmed;
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Réservation #{r.Id} confirmée.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var r = await _db.Reservations.FindAsync(id);
        if (r == null) return NotFound();
        if (r.Status != ReservationStatus.Pending) return BadRequest();

        r.Status = ReservationStatus.Rejected;
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Réservation #{r.Id} refusée.";
        return RedirectToAction(nameof(Index));
    }

    // Le client récupère la voiture
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Start(int id)
    {
        var r = await _db.Reservations.FindAsync(id);
        if (r == null) return NotFound();
        if (r.Status != ReservationStatus.Confirmed) return BadRequest();

        r.Status = ReservationStatus.InProgress;
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Réservation #{r.Id} : véhicule remis au client.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Return(int id)
    {
        var r = await _db.Reservations.Include(x => x.Car).Include(x => x.User).FirstOrDefaultAsync(x => x.Id == id);
        if (r == null) return NotFound();
        if (r.Status != ReservationStatus.InProgress) return BadRequest();
        return View(r);
    }

    // Retour du véhicule : calcul automatique de la pénalité
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int id, DateTime actualReturnDate)
    {
        var r = await _db.Reservations.Include(x => x.Car).FirstOrDefaultAsync(x => x.Id == id);
        if (r == null) return NotFound();
        if (r.Status != ReservationStatus.InProgress) return BadRequest();

        r.ActualReturnDate = actualReturnDate.Date;
        r.Penalty = ReservationService.ComputePenalty(r.EndDate, actualReturnDate, r.Car!.PricePerDay);
        r.Status = ReservationStatus.Completed;
        await _db.SaveChangesAsync();

        TempData["Success"] = r.Penalty is > 0
            ? $"Retour enregistré avec une pénalité de {r.Penalty:N0} DH."
            : "Retour enregistré, sans retard.";
        return RedirectToAction(nameof(Index));
    }
}
