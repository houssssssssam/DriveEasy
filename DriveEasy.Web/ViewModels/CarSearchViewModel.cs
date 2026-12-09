using System.ComponentModel.DataAnnotations;
using DriveEasy.Web.Models;
using DriveEasy.Web.Models.Enums;

namespace DriveEasy.Web.ViewModels;

public class CarSearchViewModel
{
    public CarCategory? Category { get; set; }
    public FuelType? Fuel { get; set; }
    public TransmissionType? Transmission { get; set; }

    [Display(Name = "Prix max / jour")]
    public decimal? MaxPrice { get; set; }

    [DataType(DataType.Date)]
    public DateTime? Start { get; set; }

    [DataType(DataType.Date)]
    public DateTime? End { get; set; }

    public bool HasDates => Start.HasValue && End.HasValue && End > Start;

    public List<Car> Cars { get; set; } = new();
}
