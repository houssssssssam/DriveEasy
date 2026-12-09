using DriveEasy.Web.Data;
using DriveEasy.Web.Models.Enums;
using DriveEasy.Web.Services;
using DriveEasy.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveEasy.Web.Controllers;

// Catalogue public
public class CarsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ReservationService _reservations;

    public CarsController(ApplicationDbContext db, ReservationService reservations)
    {
        _db = db;
        _reservations = reservations;
    }

    public async Task<IActionResult> Index(CarSearchViewModel filter)
    {
        // Avec des dates : uniquement les voitures libres sur la période
        var query = filter.HasDates
            ? _reservations.AvailableCars(filter.Start!.Value, filter.End!.Value)
            : _db.Cars.Where(c => c.IsActive);

        if (filter.Category.HasValue) query = query.Where(c => c.Category == filter.Category);
        if (filter.Fuel.HasValue) query = query.Where(c => c.Fuel == filter.Fuel);
        if (filter.Transmission.HasValue) query = query.Where(c => c.Transmission == filter.Transmission);
        if (filter.MaxPrice.HasValue) query = query.Where(c => c.PricePerDay <= filter.MaxPrice);

        filter.Cars = await query.OrderBy(c => c.PricePerDay).ToListAsync();
        return View(filter);
    }

    public async Task<IActionResult> Details(int id, DateTime? start, DateTime? end)
    {
        var car = await _db.Cars.Include(c => c.Images).FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
        if (car == null) return NotFound();

        // Périodes déjà prises, affichées dans le calendrier
        ViewBag.Booked = await _db.Reservations
            .Where(r => r.CarId == id && r.EndDate >= DateTime.Today &&
                        (r.Status == ReservationStatus.Pending ||
                         r.Status == ReservationStatus.Confirmed ||
                         r.Status == ReservationStatus.InProgress))
            .Select(r => new { start = r.StartDate.ToString("yyyy-MM-dd"), end = r.EndDate.ToString("yyyy-MM-dd") })
            .ToListAsync();

        ViewBag.Start = (start ?? DateTime.Today.AddDays(1)).ToString("yyyy-MM-dd");
        ViewBag.End = (end ?? DateTime.Today.AddDays(3)).ToString("yyyy-MM-dd");
        return View(car);
    }
}
