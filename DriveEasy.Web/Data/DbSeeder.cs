using DriveEasy.Web.Models;
using DriveEasy.Web.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DriveEasy.Web.Data;

public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string ClientRole = "Client";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        await db.Database.MigrateAsync();

        // 1. Rôles
        foreach (var role in new[] { AdminRole, ClientRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // 2. Compte admin
        var admin = await EnsureUserAsync(userManager, "admin@driveeasy.ma", "Admin@123",
            "Agence DriveEasy", "0537000000", null, null);
        if (!await userManager.IsInRoleAsync(admin, AdminRole))
            await userManager.AddToRoleAsync(admin, AdminRole);

        // 3. Clients de démonstration
        var clientsData = new[]
        {
            ("youssef.alami@gmail.com",   "Youssef Alami",    "0661234567", "AB123456", "B-11/123456"),
            ("salma.bennani@gmail.com",   "Salma Bennani",    "0662345678", "BE234567", "B-12/234567"),
            ("karim.idrissi@gmail.com",   "Karim Idrissi",    "0663456789", "BK345678", "B-13/345678"),
            ("nadia.elfassi@gmail.com",   "Nadia El Fassi",   "0664567890", "AE456789", "B-14/456789"),
            ("omar.tazi@gmail.com",       "Omar Tazi",        "0665678901", "BH567890", "B-15/567890"),
        };

        var clients = new List<ApplicationUser>();
        foreach (var (email, name, phone, cin, license) in clientsData)
        {
            var client = await EnsureUserAsync(userManager, email, "Client@123", name, phone, cin, license);
            if (!await userManager.IsInRoleAsync(client, ClientRole))
                await userManager.AddToRoleAsync(client, ClientRole);
            clients.Add(client);
        }

        // Photos ajoutées avant le passage au multi-photos : on les reprend dans CarImages
        var legacy = await db.Cars.Where(c => c.ImageUrl != null && !c.Images.Any()).ToListAsync();
        foreach (var car in legacy)
            db.CarImages.Add(new CarImage { CarId = car.Id, Url = car.ImageUrl!, SortOrder = 0 });
        if (legacy.Any()) await db.SaveChangesAsync();

        // 4. Voitures + réservations (uniquement si la base est vide)
        if (await db.Cars.AnyAsync()) return;

        var cars = new List<Car>
        {
            new() { Brand = "Dacia",    Model = "Logan",    Year = 2023, PlateNumber = "12345-A-1",  Category = CarCategory.Sedan,   Fuel = FuelType.Diesel,   Transmission = TransmissionType.Manual,    Seats = 5, PricePerDay = 250 },
            new() { Brand = "Dacia",    Model = "Sandero",  Year = 2024, PlateNumber = "23456-A-1",  Category = CarCategory.City,    Fuel = FuelType.Petrol,   Transmission = TransmissionType.Manual,    Seats = 5, PricePerDay = 280 },
            new() { Brand = "Renault",  Model = "Clio 5",   Year = 2023, PlateNumber = "34567-B-6",  Category = CarCategory.City,    Fuel = FuelType.Diesel,   Transmission = TransmissionType.Manual,    Seats = 5, PricePerDay = 300 },
            new() { Brand = "Peugeot",  Model = "208",      Year = 2024, PlateNumber = "45678-B-6",  Category = CarCategory.City,    Fuel = FuelType.Petrol,   Transmission = TransmissionType.Automatic, Seats = 5, PricePerDay = 350 },
            new() { Brand = "Hyundai",  Model = "Accent",   Year = 2023, PlateNumber = "56789-D-1",  Category = CarCategory.Sedan,   Fuel = FuelType.Petrol,   Transmission = TransmissionType.Automatic, Seats = 5, PricePerDay = 380 },
            new() { Brand = "Volkswagen", Model = "Golf 8", Year = 2024, PlateNumber = "67890-D-1",  Category = CarCategory.City,    Fuel = FuelType.Diesel,   Transmission = TransmissionType.Automatic, Seats = 5, PricePerDay = 450 },
            new() { Brand = "Hyundai",  Model = "Tucson",   Year = 2024, PlateNumber = "78901-H-6",  Category = CarCategory.Suv,     Fuel = FuelType.Hybrid,   Transmission = TransmissionType.Automatic, Seats = 5, PricePerDay = 650 },
            new() { Brand = "Toyota",   Model = "RAV4",     Year = 2023, PlateNumber = "89012-H-6",  Category = CarCategory.Suv,     Fuel = FuelType.Hybrid,   Transmission = TransmissionType.Automatic, Seats = 5, PricePerDay = 700 },
            new() { Brand = "Dacia",    Model = "Lodgy",    Year = 2022, PlateNumber = "90123-A-26", Category = CarCategory.Utility, Fuel = FuelType.Diesel,   Transmission = TransmissionType.Manual,    Seats = 7, PricePerDay = 400 },
            new() { Brand = "Tesla",    Model = "Model 3",  Year = 2024, PlateNumber = "11223-W-1",  Category = CarCategory.Sedan,   Fuel = FuelType.Electric, Transmission = TransmissionType.Automatic, Seats = 5, PricePerDay = 900 },
        };
        db.Cars.AddRange(cars);
        await db.SaveChangesAsync();

        var today = DateTime.Today;
        var reservations = new List<Reservation>
        {
            // Historique terminé (alimente le dashboard)
            Res(cars[0], clients[0], today.AddDays(-80), today.AddDays(-75), ReservationStatus.Completed, today.AddDays(-75)),
            Res(cars[2], clients[1], today.AddDays(-70), today.AddDays(-66), ReservationStatus.Completed, today.AddDays(-66)),
            Res(cars[6], clients[2], today.AddDays(-60), today.AddDays(-53), ReservationStatus.Completed, today.AddDays(-53)),
            Res(cars[3], clients[3], today.AddDays(-50), today.AddDays(-47), ReservationStatus.Completed, today.AddDays(-45)), // retour en retard
            Res(cars[0], clients[4], today.AddDays(-40), today.AddDays(-34), ReservationStatus.Completed, today.AddDays(-34)),
            Res(cars[7], clients[0], today.AddDays(-35), today.AddDays(-30), ReservationStatus.Completed, today.AddDays(-30)),
            Res(cars[5], clients[1], today.AddDays(-25), today.AddDays(-21), ReservationStatus.Completed, today.AddDays(-21)),
            Res(cars[9], clients[2], today.AddDays(-20), today.AddDays(-17), ReservationStatus.Completed, today.AddDays(-16)), // retour en retard
            Res(cars[1], clients[3], today.AddDays(-15), today.AddDays(-10), ReservationStatus.Completed, today.AddDays(-10)),
            Res(cars[6], clients[4], today.AddDays(-12), today.AddDays(-8),  ReservationStatus.Completed, today.AddDays(-8)),

            // En cours
            Res(cars[2], clients[0], today.AddDays(-2), today.AddDays(3), ReservationStatus.InProgress),
            Res(cars[7], clients[3], today.AddDays(-1), today.AddDays(4), ReservationStatus.InProgress),

            // À venir
            Res(cars[4], clients[1], today.AddDays(3),  today.AddDays(7),  ReservationStatus.Confirmed),
            Res(cars[9], clients[4], today.AddDays(5),  today.AddDays(8),  ReservationStatus.Confirmed),
            Res(cars[6], clients[2], today.AddDays(6),  today.AddDays(12), ReservationStatus.Pending),
            Res(cars[0], clients[3], today.AddDays(10), today.AddDays(13), ReservationStatus.Pending),

            // Refusée / annulée
            Res(cars[5], clients[0], today.AddDays(2),  today.AddDays(5),  ReservationStatus.Rejected),
            Res(cars[8], clients[1], today.AddDays(-5), today.AddDays(-2), ReservationStatus.Cancelled),
        };
        db.Reservations.AddRange(reservations);
        await db.SaveChangesAsync();
    }

    private static Reservation Res(Car car, ApplicationUser user, DateTime start, DateTime end,
        ReservationStatus status, DateTime? actualReturn = null)
    {
        var r = new Reservation
        {
            CarId = car.Id,
            UserId = user.Id,
            StartDate = start,
            EndDate = end,
            Status = status,
            ActualReturnDate = actualReturn,
            CreatedAt = start.AddDays(-3)
        };
        r.TotalPrice = r.Days * car.PricePerDay;

        // Pénalité : 1,5 × le prix journalier par jour de retard
        if (actualReturn.HasValue && actualReturn.Value.Date > end.Date)
        {
            var lateDays = (actualReturn.Value.Date - end.Date).Days;
            r.Penalty = lateDays * car.PricePerDay * 1.5m;
        }
        return r;
    }

    private static async Task<ApplicationUser> EnsureUserAsync(UserManager<ApplicationUser> userManager,
        string email, string password, string fullName, string phone, string? cin, string? license)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                PhoneNumber = phone,
                Cin = cin,
                DrivingLicenseNumber = license
            };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new Exception($"Seed {email} : " + string.Join(", ", result.Errors.Select(e => e.Description)));
        }
        else if (string.IsNullOrEmpty(user.FullName))
        {
            user.FullName = fullName;
            user.PhoneNumber ??= phone;
            user.EmailConfirmed = true;
            await userManager.UpdateAsync(user);
        }
        return user;
    }
}
