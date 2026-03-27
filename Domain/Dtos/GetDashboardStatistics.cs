using System;

namespace Domain.Dtos;

public class GetDashboardStatistics
{
    public int TotalProducts { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalSales { get; set; }
}
