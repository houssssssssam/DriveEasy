using System.ComponentModel.DataAnnotations;

namespace DriveEasy.Web.Models.Enums;

public enum FuelType
{
    [Display(Name = "Essence")] Petrol,
    [Display(Name = "Diesel")] Diesel,
    [Display(Name = "Hybride")] Hybrid,
    [Display(Name = "Électrique")] Electric
}
