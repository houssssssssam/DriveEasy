using System.Globalization;
using DriveEasy.Web.Data;
using DriveEasy.Web.Helpers;
using DriveEasy.Web.Models.Enums;
using DriveEasy.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveEasy.Web.Controllers;

[Authorize(Roles = DbSeeder.AdminRole)]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;

    public DashboardController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var reservations = await _db.Reservations.Include(r => r.Car).ToListAsync();

        // Chiffre d'affaires = locations terminées ou en cours (+ pénalités)
        var billed = reservations
            .Where(r => r.Status is ReservationStatus.Completed or ReservationStatus.InProgress)
            .ToList();

        var activeCars = await _db.Cars.CountAsync(c => c.IsActive);
        var rentedNow = reservations.Count(r => r.Status == ReservationStatus.InProgress);
        var adminRoleId = await _db.Roles.Where(r => r.Name == DbSeeder.AdminRole).Select(r => r.Id).FirstAsync();
        var adminCount = await _db.UserRoles.CountAsync(ur => ur.RoleId == adminRoleId);

        var vm = new DashboardViewModel
        {
            RevenueThisMonth = billed
                .Where(r => r.StartDate.Year == today.Year && r.StartDate.Month == today.Month)
                .Sum(r => r.TotalPrice + (r.Penalty ?? 0)),
            RevenueTotal = billed.Sum(r => r.TotalPrice + (r.Penalty ?? 0)),
            ActiveCars = activeCars,
            RentedNow = rentedNow,
            PendingCount = reservations.Count(r => r.Status == ReservationStatus.Pending),
            ClientsCount = await _db.Users.CountAsync() - adminCount,
            OccupancyRate = activeCars == 0 ? 0 : (int)Math.Round(100.0 * rentedNow / activeCars)
        };

        // Revenus des 6 derniers mois
        var fr = new CultureInfo("fr-FR");
        for (var i = 5; i >= 0; i--)
        {
            var month = new DateTime(today.Year, today.Month, 1).AddMonths(-i);
            vm.MonthLabels.Add(fr.TextInfo.ToTitleCase(month.ToString("MMM yyyy", fr)));
            vm.MonthRevenue.Add(billed
                .Where(r => r.StartDate.Year == month.Year && r.StartDate.Month == month.Month)
                .Sum(r => r.TotalPrice + (r.Penalty ?? 0)));
        }

        // Top 5 des voitures les plus louées
        var top = reservations
            .Where(r => r.Status is not (ReservationStatus.Rejected or ReservationStatus.Cancelled))
            .GroupBy(r => $"{r.Car!.Brand} {r.Car.Model}")
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToList();
        vm.TopCarLabels = top.Select(x => x.Name).ToList();
        vm.TopCarCounts = top.Select(x => x.Count).ToList();

        // Répartition par statut
        foreach (var status in Enum.GetValues<ReservationStatus>())
        {
            vm.StatusLabels.Add(status.DisplayName());
            vm.StatusCounts.Add(reservations.Count(r => r.Status == status));
        }

        ViewBag.Upcoming = reservations
            .Where(r => r.Status == ReservationStatus.Pending)
            .OrderBy(r => r.StartDate)
            .Take(5)
            .ToList();

        return View(vm);
    }
}
