namespace DriveEasy.Web.ViewModels;

public class DashboardViewModel
{
    public decimal RevenueThisMonth { get; set; }
    public decimal RevenueTotal { get; set; }
    public int ActiveCars { get; set; }
    public int RentedNow { get; set; }
    public int PendingCount { get; set; }
    public int ClientsCount { get; set; }
    public int OccupancyRate { get; set; }

    public List<string> MonthLabels { get; set; } = new();
    public List<decimal> MonthRevenue { get; set; } = new();
    public List<string> TopCarLabels { get; set; } = new();
    public List<int> TopCarCounts { get; set; } = new();
    public List<string> StatusLabels { get; set; } = new();
    public List<int> StatusCounts { get; set; } = new();
}
