using Microsoft.AspNetCore.Mvc;
using WebApiAsync.Data;
using WebApiAsync.Entities;
using WebApiAsync.Responses;
using WebApiAsync.Sevices;

namespace WebApiAsync.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ProductController(IProductService productService,ApplicationDbContext _context):ControllerBase
{
    [HttpGet("AllProducts")]
    public async Task<List<Product>> GetProductsAsync()
    {
        var products = await productService.GetAllProductsAsync();
        _context.LogResponse(products);
        return products;
    }
    [HttpGet]
    public async Task<Response<Product>> GetProductByIdAsync(int productId)
    {
        var product = await productService.GetProductByIdAsync(productId);
        _context.LogResponse(product);
        return product;
    }

    [HttpPost]
    public async Task<Response<string>> PostProductAsync(Product product)
    {
        var result = await productService.AddProductAsync(product);
        _context.LogResponse(result);
        return result;
    }

    [HttpPut]
    public async Task<Response<string>> PutProductAsync(Product product)
    {
        var result = await productService.UpdateProductAsync(product);
        _context.LogResponse(result);
        return result;
    }

    [HttpDelete]
    public async Task<Response<string>> DeleteProductAsync(int productId)
    {
        var result = await productService.DeleteProductAsync(productId);
        _context.LogResponse(result);
        return result;
    }
    
}