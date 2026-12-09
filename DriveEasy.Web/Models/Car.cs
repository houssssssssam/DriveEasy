using System.ComponentModel.DataAnnotations;
using DriveEasy.Web.Models.Enums;

namespace DriveEasy.Web.Models;

public class Car
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    [Display(Name = "Marque")]
    public string Brand { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    [Display(Name = "Modèle")]
    public string Model { get; set; } = string.Empty;

    [Range(2000, 2100)]
    [Display(Name = "Année")]
    public int Year { get; set; }

    [Required, MaxLength(20)]
    [Display(Name = "Immatriculation")]
    public string PlateNumber { get; set; } = string.Empty;

    [Display(Name = "Catégorie")]
    public CarCategory Category { get; set; }

    [Display(Name = "Carburant")]
    public FuelType Fuel { get; set; }

    [Display(Name = "Boîte de vitesses")]
    public TransmissionType Transmission { get; set; }

    [Range(2, 9)]
    [Display(Name = "Places")]
    public int Seats { get; set; }

    [Range(1, 100000)]
    [DataType(DataType.Currency)]
    [Display(Name = "Prix / jour (DH)")]
    public decimal PricePerDay { get; set; }

    [MaxLength(300)]
    // Photo principale (copie de la première image, pour l'affichage rapide)
    [Display(Name = "Photo")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public ICollection<CarImage> Images { get; set; } = new List<CarImage>();
}
