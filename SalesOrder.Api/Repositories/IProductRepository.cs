using SalesOrder.Api.Models;

namespace SalesOrder.Api.Repositories;

public interface IProductRepository
{
    public ValueTask<int> InsertProductAsync(Product product);
    public IQueryable<Product> SelectAllProductAsync();
    public ValueTask<Product> SelectProductByIdAsync(Guid productId);
    public ValueTask<Product> UpdateProductAsync(Product product);
    public ValueTask<Product> DeleteProductAsync(Product product);
}
