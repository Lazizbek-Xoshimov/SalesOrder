using Microsoft.EntityFrameworkCore;
using SalesOrder.Api.Contexts;
using SalesOrder.Api.Models;

namespace SalesOrder.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _dbContext;

    public ProductRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<int> InsertProductAsync(Product product)
    {
        _dbContext.Entry(product).State = EntityState.Added;
        int isModified = await _dbContext.SaveChangesAsync();

        return isModified;
    }

    public IQueryable<Product> SelectAllProductAsync() =>
         _dbContext.Products.AsNoTracking();

    public async ValueTask<Product> SelectProductByIdAsync(Guid productId) =>
        await _dbContext.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == productId);

    public async ValueTask<Product> UpdateProductAsync(Product product)
    {
        _dbContext.Entry(product).State = EntityState.Modified;
        await _dbContext.SaveChangesAsync();

        return product;
    }

    public async ValueTask<Product> DeleteProductAsync(Product product)
    {
        _dbContext.Entry(product).State = EntityState.Deleted;
        await _dbContext.SaveChangesAsync();

        return product;
    }
}
