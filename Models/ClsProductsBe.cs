namespace ecommerce.Models;

public class ClsProductsBe
{
    public int ProductId { get; set; }
    public string? Thumbnail { get; set; } 
    public required string Name { get; set; }
    public string Description { get; set; } = "";
    public required DateTime Date { get; set; }
    public float Cost { get; set; } = 0.0f;
    public float Price { get; set; } = 0.0f;
    public required int Stock { get; set; } = 0;
}