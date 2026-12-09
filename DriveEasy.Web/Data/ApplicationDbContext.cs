using DriveEasy.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DriveEasy.Web.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<CarImage> CarImages => Set<CarImage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Car>(car =>
        {
            car.HasIndex(c => c.PlateNumber).IsUnique();
            car.Property(c => c.PricePerDay).HasPrecision(10, 2);
            // Enums stockés en texte : plus lisible dans MySQL
            car.Property(c => c.Category).HasConversion<string>().HasMaxLength(20);
            car.Property(c => c.Fuel).HasConversion<string>().HasMaxLength(20);
            car.Property(c => c.Transmission).HasConversion<string>().HasMaxLength(20);
        });

        builder.Entity<CarImage>(img =>
        {
            img.HasOne(i => i.Car)
               .WithMany(c => c.Images)
               .HasForeignKey(i => i.CarId)
               .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Reservation>(res =>
        {
            res.Property(r => r.TotalPrice).HasPrecision(10, 2);
            res.Property(r => r.Penalty).HasPrecision(10, 2);
            res.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            res.Ignore(r => r.Days);

            // On ne supprime pas une voiture ou un client qui a un historique de réservations
            res.HasOne(r => r.Car)
               .WithMany(c => c.Reservations)
               .HasForeignKey(r => r.CarId)
               .OnDelete(DeleteBehavior.Restrict);

            res.HasOne(r => r.User)
               .WithMany(u => u.Reservations)
               .HasForeignKey(r => r.UserId)
               .OnDelete(DeleteBehavior.Restrict);

            // Accélère la vérification de disponibilité
            res.HasIndex(r => new { r.CarId, r.StartDate, r.EndDate });
        });
    }
}
