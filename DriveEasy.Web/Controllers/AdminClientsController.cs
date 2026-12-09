using DriveEasy.Web.Data;
using DriveEasy.Web.Models;
using DriveEasy.Web.Models.Enums;
using DriveEasy.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveEasy.Web.Controllers;

[Authorize(Roles = DbSeeder.AdminRole)]
public class AdminClientsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminClientsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var adminIds = (await _userManager.GetUsersInRoleAsync(DbSeeder.AdminRole)).Select(u => u.Id).ToList();

        var users = await _db.Users.Include(u => u.Reservations).ToListAsync();

        var clients = users
            .Where(u => !adminIds.Contains(u.Id))
            .Select(u => new ClientRowViewModel
            {
                User = u,
                ReservationsCount = u.Reservations.Count,
                TotalSpent = u.Reservations
                    .Where(r => r.Status is ReservationStatus.Completed or ReservationStatus.InProgress)
                    .Sum(r => r.TotalPrice + (r.Penalty ?? 0))
            })
            .OrderBy(c => c.User.FullName)
            .ToList();

        return View(clients);
    }
}
