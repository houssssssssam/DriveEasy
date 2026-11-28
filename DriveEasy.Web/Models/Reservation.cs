using System.ComponentModel.DataAnnotations;
using DriveEasy.Web.Models.Enums;

namespace DriveEasy.Web.Models;

public class Reservation
{
    public int Id { get; set; }

    public int CarId { get; set; }
    public Car? Car { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date de début")]
    public DateTime StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date de fin")]
    public DateTime EndDate { get; set; }

    [Display(Name = "Prix total (DH)")]
    public decimal TotalPrice { get; set; }

    [Display(Name = "Statut")]
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    [DataType(DataType.Date)]
    [Display(Name = "Date de retour réelle")]
    public DateTime? ActualReturnDate { get; set; }

    [Display(Name = "Pénalité (DH)")]
    public decimal? Penalty { get; set; }

    [Display(Name = "Créée le")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Nombre de jours facturés (minimum 1)
    public int Days => Math.Max(1, (EndDate.Date - StartDate.Date).Days);
}
