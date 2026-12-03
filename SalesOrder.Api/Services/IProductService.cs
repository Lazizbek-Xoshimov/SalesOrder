using SalesOrder.Api.Models;

namespace SalesOrder.Api.Services;

public interface IProductService
{
    public Task InsertProductAsync(Product product);
    public Task<IEnumerable<Product>> SelectAllProductAsync();
    public Task<Product> SelectProductByIdAsync(Guid productId);
    public Task UpdateProductAsync(Product product);
    public Task DeleteProductAsync(Guid productId);
}
