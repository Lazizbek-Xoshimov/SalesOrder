namespace SalesOrder.Api.Models;

public class OrderDetails
{
    // identification
    public Guid Id { get; set; }

    // quantity & price
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    // connections
    public Guid OrderId { get; set; }
    public Order Order { get; set; }

    public Guid ProductId { get; set; }
    public Product Product { get; set; }
}
