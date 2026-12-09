using DriveEasy.Web.Data;
using DriveEasy.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveEasy.Web.Controllers;

[Authorize(Roles = DbSeeder.AdminRole)]
public class AdminCarsController : Controller
{
    public const int MaxPhotos = 4;
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public AdminCarsController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var cars = await _db.Cars
            .Include(c => c.Reservations)
            .Include(c => c.Images)
            .OrderBy(c => c.Brand).ThenBy(c => c.Model)
            .ToListAsync();
        return View(cars);
    }

    public IActionResult Create() => View(new Car { Year = DateTime.Today.Year, Seats = 5 });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Car car, List<IFormFile>? photos)
    {
        photos = photos?.Where(p => p.Length > 0).ToList() ?? new();
        await ValidatePlateAsync(car);
        ValidatePhotos(photos, alreadyStored: 0);
        if (!ModelState.IsValid) return View(car);

        _db.Cars.Add(car);
        await AddPhotosAsync(car, photos);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"{car.Brand} {car.Model} ajoutée au parc.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var car = await _db.Cars.Include(c => c.Images).FirstOrDefaultAsync(c => c.Id == id);
        return car == null ? NotFound() : View(car);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Car input, List<IFormFile>? photos)
    {
        var car = await _db.Cars.Include(c => c.Images).FirstOrDefaultAsync(c => c.Id == id);
        if (car == null) return NotFound();

        photos = photos?.Where(p => p.Length > 0).ToList() ?? new();
        input.Id = id;
        await ValidatePlateAsync(input);
        ValidatePhotos(photos, alreadyStored: car.Images.Count);
        if (!ModelState.IsValid)
        {
            input.Images = car.Images;
            input.ImageUrl = car.ImageUrl;
            return View(input);
        }

        car.Brand = input.Brand;
        car.Model = input.Model;
        car.Year = input.Year;
        car.PlateNumber = input.PlateNumber;
        car.Category = input.Category;
        car.Fuel = input.Fuel;
        car.Transmission = input.Transmission;
        car.Seats = input.Seats;
        car.PricePerDay = input.PricePerDay;
        car.IsActive = input.IsActive;
        await AddPhotosAsync(car, photos);

        await _db.SaveChangesAsync();
        TempData["Success"] = "Voiture mise à jour.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePhoto(int id)
    {
        var image = await _db.CarImages.FindAsync(id);
        if (image == null) return NotFound();

        var car = await _db.Cars.Include(c => c.Images).FirstAsync(c => c.Id == image.CarId);
        car.Images.Remove(image);
        _db.CarImages.Remove(image);
        DeleteFile(image.Url);
        Reorder(car, car.Images.OrderBy(i => i.SortOrder).ToList());

        await _db.SaveChangesAsync();
        TempData["Success"] = "Photo supprimée.";
        return RedirectToAction(nameof(Edit), new { id = car.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetMainPhoto(int id)
    {
        var image = await _db.CarImages.FindAsync(id);
        if (image == null) return NotFound();

        var car = await _db.Cars.Include(c => c.Images).FirstAsync(c => c.Id == image.CarId);
        var ordered = car.Images.Where(i => i.Id != id).OrderBy(i => i.SortOrder).Prepend(image).ToList();
        Reorder(car, ordered);

        await _db.SaveChangesAsync();
        TempData["Success"] = "Photo principale modifiée.";
        return RedirectToAction(nameof(Edit), new { id = car.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var car = await _db.Cars.FindAsync(id);
        if (car == null) return NotFound();
        car.IsActive = !car.IsActive;
        await _db.SaveChangesAsync();
        TempData["Success"] = car.IsActive ? "Voiture remise en service." : "Voiture retirée du catalogue.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var car = await _db.Cars.Include(c => c.Reservations).Include(c => c.Images).FirstOrDefaultAsync(c => c.Id == id);
        if (car == null) return NotFound();

        if (car.Reservations.Any())
        {
            TempData["Error"] = "Impossible de supprimer une voiture qui a un historique de réservations. Désactivez-la plutôt.";
            return RedirectToAction(nameof(Index));
        }

        foreach (var image in car.Images) DeleteFile(image.Url);
        _db.Cars.Remove(car);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Voiture supprimée.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Méthodes utilitaires ----------

    private async Task ValidatePlateAsync(Car car)
    {
        if (await _db.Cars.AnyAsync(c => c.PlateNumber == car.PlateNumber && c.Id != car.Id))
            ModelState.AddModelError(nameof(Car.PlateNumber), "Cette immatriculation existe déjà.");
    }

    private void ValidatePhotos(List<IFormFile> photos, int alreadyStored)
    {
        if (alreadyStored + photos.Count > MaxPhotos)
            ModelState.AddModelError("photos",
                $"{MaxPhotos} photos maximum par voiture ({alreadyStored} déjà enregistrée(s)).");

        foreach (var photo in photos)
        {
            var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                ModelState.AddModelError("photos", $"{photo.FileName} : formats acceptés JPG, PNG, WEBP.");
            if (photo.Length > 5 * 1024 * 1024)
                ModelState.AddModelError("photos", $"{photo.FileName} : 5 Mo maximum.");
        }
    }

    private async Task AddPhotosAsync(Car car, List<IFormFile> photos)
    {
        var next = car.Images.Any() ? car.Images.Max(i => i.SortOrder) + 1 : 0;
        foreach (var photo in photos)
        {
            car.Images.Add(new CarImage { Url = await SaveFileAsync(photo), SortOrder = next++ });
        }
        Reorder(car, car.Images.OrderBy(i => i.SortOrder).ToList());
    }

    // Renumérote les photos et met à jour la photo principale
    private static void Reorder(Car car, List<CarImage> ordered)
    {
        for (var i = 0; i < ordered.Count; i++) ordered[i].SortOrder = i;
        car.ImageUrl = ordered.FirstOrDefault()?.Url;
    }

    private async Task<string> SaveFileAsync(IFormFile photo)
    {
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName).ToLowerInvariant()}";
        var folder = Path.Combine(_env.WebRootPath, "images", "cars");
        Directory.CreateDirectory(folder);
        await using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
        await photo.CopyToAsync(stream);
        return $"/images/cars/{fileName}";
    }

    private void DeleteFile(string url)
    {
        var path = Path.Combine(_env.WebRootPath, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }
}
