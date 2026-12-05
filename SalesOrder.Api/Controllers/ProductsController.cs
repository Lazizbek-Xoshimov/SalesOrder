using System.Net;
using Microsoft.AspNetCore.Mvc;
using SalesOrder.Api.Exceptions;
using SalesOrder.Api.Models;
using SalesOrder.Api.Services;

namespace SalesOrder.Api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpPost]
    public async Task<ActionResult> AddAsync([FromBody] Product product)
    {
        try
        {
            await _productService.AddProductAsync(product);
            return StatusCode(StatusCodes.Status201Created, product);
        }
        catch(ValidationException ex)
        {
            return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
        }
    }

    [HttpGet]
    public async Task<ActionResult<IQueryable<Product>>> GetAllAsync()
    {
        try
        {
            IQueryable<Product> products = _productService.RetrieveAllProductAsync();
            return StatusCode(StatusCodes.Status200OK, products);
        }
        catch (NotFoundException ex)
        {
            return StatusCode(StatusCodes.Status404NotFound, ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetByIdAsync([FromRoute] Guid id)
    {
        try
        {
            Product product = await _productService.RetrieveProductById(id);
            return StatusCode(StatusCodes.Status200OK, product);
        }
        catch (NotFoundException ex)
        {
            return StatusCode(StatusCodes.Status404NotFound, ex.Message);
        }
    }

    [HttpPut]
    public async Task<ActionResult> UpdateAsync([FromBody] Product product)
    {
        try
        {
            await _productService.ModifyProductAsync(product);
            return StatusCode(StatusCodes.Status200OK, product);
        }
        catch (ValidationException ex)
        {
            return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (NotFoundException ex)
        {
            return StatusCode(StatusCodes.Status404NotFound, ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsync([FromRoute] Guid id)
    {
        try
        {
            Product removedProduct = await _productService.RemoveProductByIdAsync(id);
            return StatusCode(StatusCodes.Status200OK, removedProduct);
        }
        catch (NotFoundException ex)
        {
            return StatusCode(StatusCodes.Status404NotFound, ex.Message);
        }
    }
}
