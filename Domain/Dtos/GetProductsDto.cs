using System;

namespace Domain.Dtos;

public class GetProductsDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal Price { get; set; }
}
