using System;

namespace Domain.Dtos;

public class GetProductsLowstock
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public int QuantityInStock { get; set; }
}
