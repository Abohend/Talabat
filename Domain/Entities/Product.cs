using System;
using System.ComponentModel.DataAnnotations.Schema;
namespace Domain.Entities;

public class Product: BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PictureUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }

    [ForeignKey(nameof(Brand))]
    public int BrandId { get; set; }
    public ProductBrand Brand { get; set; } = new();

    [ForeignKey(nameof(Category))]
    public int CategoryId { get; set; }
    public ProductCategory Category { get; set; } = new();
}
