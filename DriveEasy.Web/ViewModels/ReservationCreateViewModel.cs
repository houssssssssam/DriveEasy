using System.ComponentModel.DataAnnotations;
using DriveEasy.Web.Models;

namespace DriveEasy.Web.ViewModels;

public class ReservationCreateViewModel
{
    public int CarId { get; set; }
    public Car? Car { get; set; }

    [Required(ErrorMessage = "La date de début est obligatoire")]
    [DataType(DataType.Date)]
    [Display(Name = "Date de début")]
    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(1);

    [Required(ErrorMessage = "La date de fin est obligatoire")]
    [DataType(DataType.Date)]
    [Display(Name = "Date de fin")]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(3);

    // Infos du locataire (nécessaires pour le contrat)
    [Required(ErrorMessage = "Le nom est obligatoire"), MaxLength(100)]
    [Display(Name = "Nom complet")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le téléphone est obligatoire"), Phone]
    [Display(Name = "Téléphone")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "La CIN est obligatoire"), MaxLength(20)]
    [Display(Name = "CIN")]
    public string Cin { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le numéro de permis est obligatoire"), MaxLength(30)]
    [Display(Name = "N° de permis")]
    public string DrivingLicenseNumber { get; set; } = string.Empty;
}
