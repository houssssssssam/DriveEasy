using DriveEasy.Web.Models;

namespace DriveEasy.Web.ViewModels;

public class ClientRowViewModel
{
    public ApplicationUser User { get; set; } = null!;
    public int ReservationsCount { get; set; }
    public decimal TotalSpent { get; set; }
}
