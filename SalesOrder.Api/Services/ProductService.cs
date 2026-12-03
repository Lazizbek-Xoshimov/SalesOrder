using System.Data;
using Dapper;
using SalesOrder.Api.Exceptions;
using SalesOrder.Api.Models;

namespace SalesOrder.Api.Services;

public class ProductService : IProductService
{
    private readonly IDbConnection _dbConnection;

    public ProductService(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task InsertProductAsync(Product product)
    {
        string insertCommand =
            """
            INSERT INTO products (id, name, description, price, quantity, is_active, created_at)
                values
                (@Id, @Name, @Description, @Price, @Quantity, @IsActive, @CreatedAt);
            """;

        int modifiedRowsNumber = await _dbConnection.ExecuteAsync(insertCommand, new
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Quantity = product.Quantity,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        });

        if (modifiedRowsNumber.Equals(0))
            throw new ConflictException($"{product.Id} product ID already exists.");
    }

    public async Task<IEnumerable<Product>> SelectAllProductAsync()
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
            throw new NotFoundException("The products table is empty.");

        return products;
    }

    public async Task<Product> SelectProductByIdAsync(Guid productId)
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
            throw new NotFoundException($"{productId} product ID was not found.");

        return product;
    }

    public async Task UpdateProductAsync(Product product)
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
            throw new NotFoundException($"{product.Id} product ID was not found.");
    }

    public async Task DeleteProductAsync(Guid productId)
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
            throw new NotFoundException($"{productId} product ID was not found.");
    }
}
