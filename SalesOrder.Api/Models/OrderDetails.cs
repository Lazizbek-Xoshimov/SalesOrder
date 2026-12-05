using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesOrder.Api.Models;

public class OrderDetails
{
    // identification
    [Required(ErrorMessage = "The order detail ID must be entered.")]
    public Guid Id { get; set; }

    // quantity & price
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }

    [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Unit price must be greater than 0 and within decimal limits.")]
    public decimal UnitPrice { get; set; }

    // connections
    [Required(ErrorMessage = "The order ID must be entered.")]
    [ForeignKey(nameof(Order))]
    public Guid OrderId { get; set; }
    public Order Order { get; set; }

    [Required(ErrorMessage = "The product ID must be entered.")]
    [ForeignKey(nameof(Product))]
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
}
