namespace SalesOrder.Api.Models;

public class Product
{
    // basic information
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // price & warehause
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    // markers of state & time
    public bool IsActive { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
