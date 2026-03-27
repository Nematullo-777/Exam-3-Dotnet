using System;

namespace Domain.Dtos;

public class GetSupplierWithProducts
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = null!;
    public List<GetProductsDatailsById> Products { get; set; } = null!;
}
