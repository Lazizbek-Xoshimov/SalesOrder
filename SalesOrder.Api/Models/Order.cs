namespace SalesOrder.Api.Models;

public class Order
{
    // identification
    public Guid Id { get; set; }
    public string OrderNumber { get; set; }
    public DateTime OrderDate { get; set; }

    // customer information
    public string CustomerName { get; set; }
    public string CustomerPhone { get; set; }

    // status & payment
    public string Status { get; set; }
    public string PaymentStatus { get; set; }

    // timestamps
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
