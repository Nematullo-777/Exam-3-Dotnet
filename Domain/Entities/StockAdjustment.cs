using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Domain.Entities;

public class StockAdjustment
{
    [Key]
    public int Id { get; set; }

    public int ProductId { get; set; }
    public int AdjustmentAmount { get; set; }
    public string Reason { get; set; } = null!;
    public DateTime AdjustmentDate { get; set; }

    [JsonIgnore]
    public Product? Product { get; set; }
}
