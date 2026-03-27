using System;

namespace Domain.Dtos;

public class GetProductsDatailsById
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal Price { get; set; }
    public int QuantityInStock { get; set; }
    public string Category { get; set; } = null!;
    public string Supplier { get; set; } = null!;
    public List<GetSalesFromDateToDate> Sales { get; set; } = null!;
    public List<GetStockAdjustmentsHistoryProductId> Adjustments { get; set; } = null!;
}
