using System;

namespace Domain.Dtos;

public class GetSalesTopProducts
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public int TotalSold { get; set; }
}
