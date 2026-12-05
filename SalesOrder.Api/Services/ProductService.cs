using SalesOrder.Api.Exceptions;
using SalesOrder.Api.Models;
using SalesOrder.Api.Repositories;

namespace SalesOrder.Api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task AddProductAsync(Product product)
    {
        if (product is null)
            throw new ValidationException("Product is null.");

        int isModified = await _productRepository.InsertProductAsync(product);

        if (isModified.Equals(0))
            throw new Exception($"{product.Id} product ID already exists.");
    }

    public IQueryable<Product> RetrieveAllProductAsync()
    {
        IQueryable<Product> products = _productRepository.SelectAllProductAsync();

        if (products.Count().Equals(0))
            throw new NotFoundException("The products table is empty.");

        return products;
    }

    public async Task<Product> RetrieveProductById(Guid productId)
    {
        Product product = await _productRepository.SelectProductByIdAsync(productId);

        if (product is null)
            throw new NotFoundException($"{productId} product ID was not found.");

        return product;
    }

    public async Task<Product> ModifyProductAsync(Product product)
    {
        if (product is null)
            throw new ValidationException("Product is null.");

        Product modifiedProduct = await _productRepository.SelectProductByIdAsync(product.Id);
            
        if (modifiedProduct is null)
            throw new NotFoundException($"{product.Id} product ID was not found.");

        return await _productRepository.UpdateProductAsync(product);
    }

    public async Task<Product> RemoveProductByIdAsync(Guid productId)
    {
        Product product = await _productRepository.SelectProductByIdAsync(productId);

        if (product is null)
            throw new NotFoundException($"{productId} product ID was not found.");

        await _productRepository.DeleteProductAsync(product);

        return product;
    }
}
