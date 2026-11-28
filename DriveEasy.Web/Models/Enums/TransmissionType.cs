using System.ComponentModel.DataAnnotations;

namespace DriveEasy.Web.Models.Enums;

public enum TransmissionType
{
    [Display(Name = "Manuelle")] Manual,
    [Display(Name = "Automatique")] Automatic
}
