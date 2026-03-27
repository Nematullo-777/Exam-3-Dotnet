using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Domain.Entities;

public class Category
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [JsonIgnore]//Устод ин код хамин листро дар свагер игнор мекунад.
    public List<Product>? Products { get; set; }
}
