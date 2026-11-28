using System.ComponentModel.DataAnnotations;

namespace DriveEasy.Web.Models.Enums;

public enum ReservationStatus
{
    [Display(Name = "En attente")] Pending,
    [Display(Name = "Confirmée")] Confirmed,
    [Display(Name = "Refusée")] Rejected,
    [Display(Name = "En cours")] InProgress,
    [Display(Name = "Terminée")] Completed,
    [Display(Name = "Annulée")] Cancelled
}
