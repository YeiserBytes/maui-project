namespace ecommerce.Models;

public class ClsClientsBe
{
    public int ClientId { get; set; }
    public string? Avatar { get; set; }
    public required string Name { get; set; }
    public required string LastName { get; set; }
    public required string Address { get; set; }
    public required string PhoneNumber { get; set; }
    public DateTime Date { get; set; }
    public required string Mail { get; set; }
}