using System.Diagnostics;
using DriveEasy.Web.Data;
using DriveEasy.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveEasy.Web.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var featured = await _db.Cars
            .Where(c => c.IsActive)
            .OrderByDescending(c => c.Reservations.Count)
            .Take(6)
            .ToListAsync();

        ViewBag.CarsCount = await _db.Cars.CountAsync(c => c.IsActive);
        return View(featured);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
