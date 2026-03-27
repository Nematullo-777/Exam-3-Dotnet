using System;

namespace Domain.Dtos;

public class GetProductFromSupplier
{
    public string Name { get; set; } = null!;

    public List<GetProductFromSupplier> Products { get; set; } = null!;
}
