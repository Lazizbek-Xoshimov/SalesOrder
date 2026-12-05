using SalesOrder.Api.Models;

namespace SalesOrder.Api.Services;

public interface IProductService
{
    public Task AddProductAsync(Product product);
    public IQueryable<Product> RetrieveAllProductAsync();
    public Task<Product> RetrieveProductById(Guid productId);
    public Task<Product> ModifyProductAsync(Product product);
    public Task<Product> RemoveProductByIdAsync(Guid productId);
}
