using WebApiAsync.Entities;
using WebApiAsync.Responses;

namespace WebApiAsync.Sevices;

public interface IProductService
{
    Task<List<Product>> GetAllProductsAsync();
    Task<Response<Product>> GetProductByIdAsync(int productId);
    Task<Response<string>> AddProductAsync(Product product);
    Task<Response<string>> UpdateProductAsync(Product product);
    Task<Response<string>> DeleteProductAsync(int productId);
}