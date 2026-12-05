using System.ComponentModel.DataAnnotations;

namespace SalesOrder.Api.Models;

public class Order
{
    // identification
    [Key]
    [Required(ErrorMessage = "The order ID must be entered.")]
    public Guid Id { get; set; }

    [Required(ErrorMessage = "The order number must be entered.")]
    [MaxLength(50, ErrorMessage = "No more than 50 characters.")]
    public string OrderNumber { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime OrderDate { get; set; }

    // customer information
    [Required(ErrorMessage = "The customer name must be entered.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Customer name must be between 2 and 200 characters.")]
    public string CustomerName { get; set; }

    [Required(ErrorMessage = "The customer phone must be entered.")]
    [MaxLength(30, ErrorMessage = "No more than 30 characters.")]
    [Phone(ErrorMessage = "A valid phone number must be provided.")]
    public string CustomerPhone { get; set; }

    // status & payment
    [AllowedValues(Status.Pending, Status.Confirmed, Status.Shipped, Status.Delivered, Status.Cancelled,
        ErrorMessage = "Status must be Pending, Confirmed, Shipped, Delivered, or Cancelled.")]
    public Status Status { get; set; }

    [AllowedValues(PaymentStatus.Unpaid, PaymentStatus.Paid, PaymentStatus.Refunded,
        ErrorMessage = "Payment status must be Unpaid, Paid, or Refunded.")]
    public PaymentStatus PaymentStatus { get; set; }

    // timestamps
    [DataType(DataType.DateTime)]
    public DateTime? CreatedAt { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime? UpdatedAt { get; set; }
}

public enum Status
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled
}

public enum PaymentStatus
{
    Unpaid,
    Paid,
    Refunded
}