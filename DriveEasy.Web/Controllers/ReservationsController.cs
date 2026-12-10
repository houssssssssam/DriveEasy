using DriveEasy.Web.Data;
using DriveEasy.Web.Models;
using DriveEasy.Web.Models.Enums;
using DriveEasy.Web.Services;
using DriveEasy.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveEasy.Web.Controllers;

// Espace client
[Authorize]
public class ReservationsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ReservationService _reservations;
    private readonly ReservationNotifier _notifier;
    private readonly UserManager<ApplicationUser> _userManager;

    public ReservationsController(ApplicationDbContext db, ReservationService reservations,
        ReservationNotifier notifier, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _reservations = reservations;
        _notifier = notifier;
        _userManager = userManager;
    }

    public async Task<IActionResult> Create(int carId, DateTime? start, DateTime? end)
    {
        if (User.IsInRole(DbSeeder.AdminRole)) return AdminCannotBook(carId);

        var car = await _db.Cars.FirstOrDefaultAsync(c => c.Id == carId && c.IsActive);
        if (car == null) return NotFound();

        var user = (await _userManager.GetUserAsync(User))!;
        var vm = new ReservationCreateViewModel
        {
            CarId = car.Id,
            Car = car,
            FullName = user.FullName ?? string.Empty,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            Cin = user.Cin ?? string.Empty,
            DrivingLicenseNumber = user.DrivingLicenseNumber ?? string.Empty
        };
        if (start.HasValue) vm.StartDate = start.Value;
        if (end.HasValue) vm.EndDate = end.Value;
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReservationCreateViewModel vm)
    {
        if (User.IsInRole(DbSeeder.AdminRole)) return AdminCannotBook(vm.CarId);

        var car = await _db.Cars.FirstOrDefaultAsync(c => c.Id == vm.CarId && c.IsActive);
        if (car == null) return NotFound();
        vm.Car = car;

        if (vm.StartDate.Date < DateTime.Today)
            ModelState.AddModelError(nameof(vm.StartDate), "La date de début ne peut pas être dans le passé.");
        if (vm.EndDate.Date <= vm.StartDate.Date)
            ModelState.AddModelError(nameof(vm.EndDate), "La date de fin doit être après la date de début.");

        if (!ModelState.IsValid) return View(vm);

        var user = (await _userManager.GetUserAsync(User))!;
        var reservation = new Reservation
        {
            CarId = car.Id,
            UserId = user.Id,
            StartDate = vm.StartDate.Date,
            EndDate = vm.EndDate.Date,
            TotalPrice = ReservationService.ComputeTotal(vm.StartDate, vm.EndDate, car.PricePerDay),
            Status = ReservationStatus.Pending
        };

        // Vérification + enregistrement dans une transaction (évite la double réservation)
        if (!await _reservations.TryCreateAsync(reservation))
        {
            ModelState.AddModelError(string.Empty,
                "Cette voiture est déjà réservée sur une partie de cette période. Choisissez d'autres dates.");
            return View(vm);
        }

        // Mise à jour du profil (utilisé dans le contrat)
        user.FullName = vm.FullName;
        user.PhoneNumber = vm.PhoneNumber;
        user.Cin = vm.Cin;
        user.DrivingLicenseNumber = vm.DrivingLicenseNumber;
        await _userManager.UpdateAsync(user);
        if (!await _userManager.IsInRoleAsync(user, DbSeeder.AdminRole) &&
            !await _userManager.IsInRoleAsync(user, DbSeeder.ClientRole))
        {
            await _userManager.AddToRoleAsync(user, DbSeeder.ClientRole);
        }

        // L'admin est prévenu en temps réel
        await _notifier.ReservationCreatedAsync(reservation, car, user);

        TempData["Success"] = $"Réservation envoyée ! Elle est en attente de validation par l'agence.";
        return RedirectToAction(nameof(Mine));
    }

    public async Task<IActionResult> Mine()
    {
        // L'admin n'a pas de réservations personnelles : il gère celles de l'agence
        if (User.IsInRole(DbSeeder.AdminRole)) return RedirectToAction("Index", "AdminReservations");

        var userId = _userManager.GetUserId(User);
        var list = await _db.Reservations
            .Include(r => r.Car)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.StartDate)
            .ToListAsync();
        return View(list);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = _userManager.GetUserId(User);
        var r = await _db.Reservations.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        if (r == null) return NotFound();

        if (r.Status is ReservationStatus.Pending or ReservationStatus.Confirmed)
        {
            r.Status = ReservationStatus.Cancelled;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Réservation annulée.";
        }
        else
        {
            TempData["Error"] = "Cette réservation ne peut plus être annulée.";
        }
        return RedirectToAction(nameof(Mine));
    }

    // Contrat PDF : accessible au client concerné et à l'admin
    public async Task<IActionResult> Contract(int id)
    {
        var r = await _db.Reservations
            .Include(x => x.Car)
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (r == null) return NotFound();

        var isOwner = r.UserId == _userManager.GetUserId(User);
        if (!isOwner && !User.IsInRole(DbSeeder.AdminRole)) return Forbid();

        if (r.Status is not (ReservationStatus.Confirmed or ReservationStatus.InProgress or ReservationStatus.Completed))
        {
            TempData["Error"] = "Le contrat est disponible une fois la réservation confirmée.";
            return RedirectToAction(nameof(Mine));
        }

        var pdf = ContractPdfGenerator.Generate(r);
        return File(pdf, "application/pdf", $"Contrat-DE-{r.Id:D5}.pdf");
    }

    private IActionResult AdminCannotBook(int carId)
    {
        TempData["Error"] = "Le compte administrateur gère les réservations mais ne peut pas en faire.";
        return RedirectToAction("Details", "Cars", new { id = carId });
    }
}
