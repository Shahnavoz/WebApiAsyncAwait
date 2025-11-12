using System.Net;
using Dapper;
using WebApiAsync.Data;
using WebApiAsync.Entities;
using WebApiAsync.Responses;

namespace WebApiAsync.Sevices;

public class ProductService(ApplicationDbContext _context):IProductService
{
    public async Task<List<Product>> GetAllProductsAsync()
    {
        using var conn = _context.GetConnection();
        conn.Open();
        string query = "select * from Products";
        var products = await conn.QueryAsync<Product>(query);
        return products.ToList();
    }
    public async Task<Response<Product>> GetProductByIdAsync(int productId)
    {
        try
        {
            using var conn = _context.GetConnection();
            conn.Open();
            string query = "select * from Products where Id = @productId";
            var product = await conn.QuerySingleOrDefaultAsync<Product>(query, new { productId });
            return product==null ? new Response<Product>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<Product>(HttpStatusCode.OK,"Product Found!",product);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<Product>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }

    public async Task<Response<string>> AddProductAsync(Product product)
    {
        try
        {
            using var conn=_context.GetConnection();
            conn.Open();
            string query =
                "insert into products(productName,categoryId,companyId,price) values(@productName,@categoryId,@companyId,@price)";
            var result = await conn.ExecuteAsync(query,product);
            return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<string>(HttpStatusCode.OK,"Product Added!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }

    public async Task<Response<string>> UpdateProductAsync(Product product)
    {
        try
        {
            using var conn = _context.GetConnection();
            conn.Open();
            string query ="update products set productName=@productName,categoryId=@categoryId,companyId=@companyId,price=@price where id=@productId";
            var result = await conn.ExecuteAsync(query,product);
            return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<string>(HttpStatusCode.OK,"Product Updated!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }

    public async Task<Response<string>> DeleteProductAsync(int productId)
    {
        try
        {
            using var conn = _context.GetConnection();
            conn.Open();
            string query="delete from products where id=@productId";
            var result = await conn.ExecuteAsync(query, new { productId });
            return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<string>(HttpStatusCode.OK,"Product Deleted!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }
}