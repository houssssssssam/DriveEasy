using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace DriveEasy.Web.Models;

public class ApplicationUser : IdentityUser
{
    [MaxLength(100)]
    [Display(Name = "Nom complet")]
    public string? FullName { get; set; }

    [MaxLength(20)]
    [Display(Name = "CIN")]
    public string? Cin { get; set; }

    [MaxLength(30)]
    [Display(Name = "N° de permis")]
    public string? DrivingLicenseNumber { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
