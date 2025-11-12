using System.Net;
using Dapper;
using WebApiAsync.Data;
using WebApiAsync.Entities;
using WebApiAsync.Responses;

namespace WebApiAsync.Sevices;

public class UserService(ApplicationDbContext _context):IUserService
{
    public async Task<List<User>> GetUsersAsync()
    {
        using var conn=_context.GetConnection();
        conn.Open();
        string query = "select * from Users";
        var users = await conn.QueryAsync<User>(query);
        return users.ToList();
    }

    public async Task<Response<User>> GetUserByIdAsync(int Id)
    {
        try
        {
            using var conn = _context.GetConnection();
            conn.Open();
            string query = "select * from Users where Id = @Id";
            var user = await conn.QuerySingleOrDefaultAsync<User>(query, new { Id });
            return user==null ? new Response<User>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<User>(HttpStatusCode.OK,"User successfully found",user);

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<User>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }

    public async Task<Response<string>> AddUserAsync(User user)
    {
        try
        {
            using var conn=_context.GetConnection();
            conn.Open();
            string query="insert into users (name,email,phone) values (@name,@email,@phone)";
            var result = await conn.QuerySingleOrDefaultAsync(query, new { user});
            return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<string>(HttpStatusCode.OK,"User successfully added",result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }

    public async Task<Response<string>> UpdateUserAsync(User user)
    {
        try
        {
            using var conn = _context.GetConnection();
            conn.Open();
            string query="update users set name=@name,email=@email,phone=@phone where Id = @Id";
            var result=await conn.QuerySingleOrDefaultAsync(query,new { user});
            return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<string>(HttpStatusCode.OK,"User successfully updated",result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }

    public async Task<Response<string>> DeleteUserAsync(int userId)
    {
        try
        {
            using var conn=_context.GetConnection();
            conn.Open();
            string query = "delete from users where Id = @Id";
            var result = await conn.QuerySingleOrDefaultAsync(query, new { userId });
            return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                :  new Response<string>(HttpStatusCode.OK,"User successfully deleted",result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }
}