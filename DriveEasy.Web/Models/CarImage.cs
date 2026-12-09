using System.ComponentModel.DataAnnotations;

namespace DriveEasy.Web.Models;

// Photo d'une voiture (4 maximum). SortOrder = 0 : photo principale.
public class CarImage
{
    public int Id { get; set; }

    public int CarId { get; set; }
    public Car? Car { get; set; }

    [Required, MaxLength(300)]
    public string Url { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
