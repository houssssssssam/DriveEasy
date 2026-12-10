using System.ComponentModel.DataAnnotations;

namespace DriveEasy.Web.Models.Enums;

public enum CarCategory
{
    [Display(Name = "Citadine")] City,
    [Display(Name = "Berline")] Sedan,
    [Display(Name = "SUV")] Suv,
    [Display(Name = "Utilitaire")] Utility,
    [Display(Name = "Sportive")] Sport
}
