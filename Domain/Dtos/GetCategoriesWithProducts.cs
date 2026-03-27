using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos;

public class GetCategoriesWithProducts
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = null!;
    public List<GetProductsDto> Products { get; set; } = [];
}
