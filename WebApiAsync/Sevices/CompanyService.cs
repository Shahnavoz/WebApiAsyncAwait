using System.Net;
using Dapper;
using WebApiAsync.Data;
using WebApiAsync.Entities;
using WebApiAsync.Responses;

namespace WebApiAsync.Sevices;

public class CompanyService(ApplicationDbContext _context):ICompanyService
{
    public async Task<List<Company>> GetCompaniesAsync()
    {
        using var conn = _context.GetConnection();
        conn.Open();
        string query = "select * from Companies";
        var companies = await conn.QueryAsync<Company>(query);
        return companies.ToList();
    }

    public async Task<Response<Company>> GetCompanyByIdAsync(int companyId)
    {
        try
        {
            using var conn = _context.GetConnection();
            conn.Open();
            string query = "select * from Companies where Id = @Id";
            var company =await conn.QueryFirstOrDefaultAsync<Company>(query, new { Id = companyId });
            return company==null ? new Response<Company>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<Company>(HttpStatusCode.OK,"Company found!",company);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<Company>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }

    public async Task<Response<string>> AddCompanyAsync(Company company)
    {
        try
        {
           using var conn = _context.GetConnection();
           conn.Open();
           string query = "insert into Companies (Name,description) values (@Name,@description)";
           var result =await conn.ExecuteAsync(query,company);
           return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
               : new Response<string>(HttpStatusCode.OK,"Company added!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }

    public async Task<Response<string>> UpdateCompanyAsync(Company company)
    {
        try
        {
            using var conn=_context.GetConnection();
            conn.Open();
            string query="update Companies set Name=@Name,description=@description where Id=@Id";
            var result =await conn.ExecuteAsync(query,company);
            return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<string>(HttpStatusCode.OK,"Company updated!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }

    public async Task<Response<string>> DeleteCompanyAsync(int companyId)
    {
        try
        {
            using var conn=_context.GetConnection();
            conn.Open();
            string query = "delete from Companies where Id = @Id";
            var result =await conn.ExecuteAsync(query, new { Id = companyId });
            return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<string>(HttpStatusCode.OK,"Company deleted!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!");
        }
    }
}