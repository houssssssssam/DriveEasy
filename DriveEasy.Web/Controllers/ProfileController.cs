using DriveEasy.Web.Data;
using DriveEasy.Web.Helpers;
using DriveEasy.Web.Models;
using DriveEasy.Web.Models.Enums;
using DriveEasy.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveEasy.Web.Controllers;

// Page "Mon profil" : infos personnelles + changement de mot de passe
[Authorize]
public class ProfileController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public ProfileController(ApplicationDbContext db, UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _db = db;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = (await _userManager.GetUserAsync(User))!;
        var vm = await BuildPageAsync(user);
        vm.Info = new ProfileInfoViewModel
        {
            FullName = user.FullName ?? string.Empty,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            Cin = user.Cin,
            DrivingLicenseNumber = user.DrivingLicenseNumber
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateInfo([Bind(Prefix = "Info")] ProfileInfoViewModel info)
    {
        var user = (await _userManager.GetUserAsync(User))!;

        // On ne valide que le formulaire envoyé
        foreach (var key in ModelState.Keys.Where(k => k.StartsWith("Password")).ToList())
            ModelState.Remove(key);

        if (!ModelState.IsValid)
        {
            var page = await BuildPageAsync(user);
            page.Info = info;
            return View("Index", page);
        }

        user.FullName = info.FullName;
        user.PhoneNumber = info.PhoneNumber;
        user.Cin = info.Cin;
        user.DrivingLicenseNumber = info.DrivingLicenseNumber;
        await _userManager.UpdateAsync(user);

        TempData["Success"] = "Vos informations ont été mises à jour.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword([Bind(Prefix = "Password")] ChangePasswordViewModel password)
    {
        var user = (await _userManager.GetUserAsync(User))!;

        foreach (var key in ModelState.Keys.Where(k => k.StartsWith("Info")).ToList())
            ModelState.Remove(key);

        if (ModelState.IsValid)
        {
            var result = await _userManager.ChangePasswordAsync(user, password.CurrentPassword, password.NewPassword);
            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["Success"] = "Mot de passe modifié.";
                return RedirectToAction(nameof(Index));
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError("Password", IdentityErrorTranslator.Translate(error));
        }

        var page = await BuildPageAsync(user);
        page.Info = new ProfileInfoViewModel
        {
            FullName = user.FullName ?? string.Empty,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            Cin = user.Cin,
            DrivingLicenseNumber = user.DrivingLicenseNumber
        };
        ViewBag.OpenPassword = true;
        return View("Index", page);
    }

    private async Task<ProfilePageViewModel> BuildPageAsync(ApplicationUser user)
    {
        var reservations = await _db.Reservations.Where(r => r.UserId == user.Id).ToListAsync();
        return new ProfilePageViewModel
        {
            Email = user.Email ?? string.Empty,
            IsAdmin = await _userManager.IsInRoleAsync(user, DbSeeder.AdminRole),
            ReservationsCount = reservations.Count,
            ActiveReservations = reservations.Count(r =>
                r.Status is ReservationStatus.Pending or ReservationStatus.Confirmed or ReservationStatus.InProgress),
            TotalSpent = reservations
                .Where(r => r.Status is ReservationStatus.Completed or ReservationStatus.InProgress)
                .Sum(r => r.TotalPrice + (r.Penalty ?? 0))
        };
    }
}
