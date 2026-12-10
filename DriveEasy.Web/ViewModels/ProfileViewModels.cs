using System.ComponentModel.DataAnnotations;

namespace DriveEasy.Web.ViewModels;

public class ProfileInfoViewModel
{
    [Required(ErrorMessage = "Le nom complet est obligatoire."), MaxLength(100)]
    [Display(Name = "Nom complet")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le téléphone est obligatoire.")]
    [Phone(ErrorMessage = "Numéro de téléphone invalide.")]
    [Display(Name = "Téléphone")]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(20)]
    [Display(Name = "CIN")]
    public string? Cin { get; set; }

    [MaxLength(30)]
    [Display(Name = "N° de permis")]
    public string? DrivingLicenseNumber { get; set; }
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Le mot de passe actuel est obligatoire.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe actuel")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nouveau mot de passe est obligatoire.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "6 caractères minimum.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nouveau mot de passe")]
    public string NewPassword { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirmer le nouveau mot de passe")]
    [Compare(nameof(NewPassword), ErrorMessage = "Les deux mots de passe ne correspondent pas.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ProfilePageViewModel
{
    public string Email { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
    public int ReservationsCount { get; set; }
    public int ActiveReservations { get; set; }
    public decimal TotalSpent { get; set; }

    public ProfileInfoViewModel Info { get; set; } = new();
    public ChangePasswordViewModel Password { get; set; } = new();
}
