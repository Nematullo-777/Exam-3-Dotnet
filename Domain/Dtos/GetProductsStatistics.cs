using System;

namespace Domain.Dtos;

public class GetProductsStatistics
{
    public int TotalProducts { get; set; }
    public decimal AveragePrice { get; set; }
    public int TotalSold { get; set; }

}
