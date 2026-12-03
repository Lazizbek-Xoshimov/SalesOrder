using System.Data;
using System.Data.Common;
using Dapper;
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
    public async Task<ActionResult> AddProductAsync([FromBody] Product product)
    {
        try
        {
            await _productService.InsertProductAsync(product);
            return Created();
        }
        catch(ConflictException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAllProductAsync()
    {
        try
        {
            IEnumerable<Product> products = await _productService.SelectAllProductAsync();
            return Ok(products);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProductByIdAsync([FromRoute] Guid id)
    {
        try
        {
            Product product = await _productService.SelectProductByIdAsync(id);
            return Ok(product);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPut]
    public async Task<ActionResult> UpdateProductAsync([FromBody] Product product)
    {
        try
        {
            await _productService.UpdateProductAsync(product);
            return Ok();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProductAsync([FromRoute] Guid id)
    {
        try
        {
            await _productService.DeleteProductAsync(id);
            return Ok();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
