using System.Data;
using System.Data.Common;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using SalesOrder.Api.Models;

namespace SalesOrder.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IDbConnection _dbConnection;

    public ProductsController(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    [HttpPost]
    public async Task<ActionResult> AddProductAsync([FromBody] Product product)
    {
        string insertCommand =
            """
            INSERT INTO products (id, name, description, price, quantity, is_active, created_at)
                values
                (@Id, @Name, @Description, @Price, @Quantity, @IsActive, @CreatedAt);
            """;

        int modifiedRowsNumber = await _dbConnection.ExecuteAsync(insertCommand, new
        {
            Id = Guid.NewGuid(),
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Quantity = product.Quantity,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        });

        if (modifiedRowsNumber.Equals(0))
            return Conflict();

        return Created();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAllProductAsync()
    {
        string selectAllQuery =
            """
            SELECT 
                id,
                name,
                description,
                price,
                quantity,
                is_active AS isactive,
                created_at AS createdat,
                updated_at AS updatedat
            FROM products;
            """;

        var products = await _dbConnection.QueryAsync<Product>(selectAllQuery);

        if (products.Count().Equals(0))
            return NotFound();

        return Ok(products);
    }

    [HttpGet("{productId}")]
    public async Task<ActionResult<Product>> GetProductByIdAsync([FromRoute] Guid productId)
    {
        string selectProductQuery =
            """
            SELECT 
                id,
                name,
                description,
                price,
                quantity,
                is_active AS isactive,
                created_at AS createdat,
                updated_at AS updatedat
            FROM products
            WHERE id = @Id;
            """;

        Product product = await _dbConnection.QueryFirstOrDefaultAsync<Product>(selectProductQuery, new
        {
            Id = productId
        });

        if (product is null)
            return NotFound();

        return Ok(product);
    }

    [HttpPut]
    public async Task<ActionResult> UpdateProductAsync([FromBody] Product product)
    {
        string updateQuery =
            """
            UPDATE products 
            SET
                name = @Name,
                description = @Description,
                price = @Price,
                quantity = @Quantity,
                is_active = @IsActive,
                created_at = @CreatedAt,
                updated_at = @UpdatedAt
            WHERE id = @Id;
            """;

        int modifiedRowsNumber = await _dbConnection.ExecuteAsync(updateQuery, new
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Quantity = product.Quantity,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = DateTime.UtcNow
        });

        if (modifiedRowsNumber.Equals(0))
            return NotFound();

        return Ok();
    }

    [HttpDelete("{productId}")]
    public async Task<ActionResult> DeleteProductAsync([FromRoute] Guid productId)
    {
        string deleteQuery =
            """
            DELETE FROM products WHERE id = @Id;
            """;

        int modifiedRowsNumber = await _dbConnection.ExecuteAsync(deleteQuery, new
        {
            Id = productId
        });

        if (modifiedRowsNumber.Equals(0))
            return NotFound();

        return Ok();
    }
}
