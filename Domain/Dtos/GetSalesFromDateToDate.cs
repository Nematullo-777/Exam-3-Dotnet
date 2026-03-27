using System;

namespace Domain.Dtos;

public class GetSalesFromDateToDate
{
    public int SaleId { get; set; }
    public string ProductName { get; set; } = null!;
    public int QuantitySold { get; set; }
    public DateTime SaleDate { get; set; }
}
