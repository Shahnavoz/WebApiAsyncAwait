using System.Net;
using Dapper;
using WebApiAsync.Data;
using WebApiAsync.Entities;
using WebApiAsync.Responses;

namespace WebApiAsync.Sevices;

public class CategoryService(ApplicationDbContext context):ICategoryService
{
    public async Task<List<Category>> GetCategoriesAsync()
    {
        await using var conn = context.GetConnection();
        conn.Open();
        string query = "select * from categories";
        var categories =await conn.QueryAsync<Category>(query);
        return categories.ToList();

    }

    public async Task<Response<Category>> GetCategoryByIdAsync(int categoryId)
    {
        try
        {
            using var conn = context.GetConnection();
            conn.Open();
            string query = "select * from categories where id = @categoryId";
            var category = await conn.QueryFirstOrDefaultAsync<Category>(query, new { CategoryId = categoryId });
            return category==null ? new Response<Category>(HttpStatusCode.InternalServerError,"Innternal Server Error!")
                : new Response<Category>(HttpStatusCode.OK,"Found successfully", category);

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<Category>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }

    public async Task<Response<string>> AddCategoryAsync(Category category)
    {
        try
        {
            using var conn = context.GetConnection();
            conn.Open();
            string query = "insert into categories (categoryName,description) values (@categoryName,@description)";
            var result= await conn.ExecuteAsync(query, category);
            return result > 0 
                ? new Response<string>(HttpStatusCode.OK, "Success")
                : new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }

    public async Task<Response<string>> UpdateCategoryAsync(Category category)
    {
        try
        {
            using var conn = context.GetConnection();
            conn.Open();
            string query = "update categories set categoryName = @categoryName where id = @id";
            var result= await conn.ExecuteAsync(query, category);
            return result > 0
                ? new Response<string>(HttpStatusCode.OK, "Success")
                : new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }

    public async Task<Response<string>> DeleteCategoryAsync(int categoryId)
    {
        try
        {
           using var conn=context.GetConnection();
           conn.Open();
           string query = "delete from categories where id = @categoryId";
           var result = await conn.ExecuteAsync(query, new { CategoryId = categoryId });
           
           return result > 0
                ? new Response<string>(HttpStatusCode.OK,"Success") : new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }
}