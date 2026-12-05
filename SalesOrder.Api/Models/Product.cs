using System.ComponentModel.DataAnnotations;

namespace SalesOrder.Api.Models;

public class Product
{
    // basic information
    [Key]
    [Required(ErrorMessage = "The product ID must be entered.")]
    public Guid Id { get; set; }

    [Required(ErrorMessage = "The product Name must be entered.")]
    [MaxLength(50, ErrorMessage = "No more than 50 characters.")]
    public string Name { get; set; }

    [MaxLength(255, ErrorMessage = "No more than 255 characters.")]
    public string Description { get; set; }

    // price & warehause
    [Range(0.1, (double)decimal.MaxValue, ErrorMessage = "Exceeded the maximum value for decimal.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Exeeded the maximum value for integer.")]
    public int Quantity { get; set; }

    // markers of state & time
    [AllowedValues(true, false, ErrorMessage = "true or false value must be provided.")]
    public bool IsActive { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime? CreatedAt { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime? UpdatedAt { get; set; }
}
