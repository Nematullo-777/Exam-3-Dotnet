using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Domain.Entities;

public class Sale
{
    [Key]
    public int Id { get; set; }

    public int ProductId { get; set; }
    public int QuantitySold { get; set; }
    public DateTime SaleDate { get; set; }

    [JsonIgnore]
    public Product Product { get; set; } = null!;
}
