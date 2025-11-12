using Microsoft.AspNetCore.Mvc;
using WebApiAsync.Data;
using WebApiAsync.Entities;
using WebApiAsync.Responses;
using WebApiAsync.Sevices;

namespace WebApiAsync.Controllers;
[ApiController]
[Route("api/[controller]")]
public class CompanyController(ICompanyService companyService,ApplicationDbContext context):ControllerBase
{
    [HttpGet("GetCompanies")]
    public async Task<List<Company>> GetCompaniesAsync()
    {
        var companies = await companyService.GetCompaniesAsync();
        context.LogResponse(companies);
        return companies;
    }
    [HttpGet]
    public async Task<Response<Company>> GetCompanyByIdAsync(int companyId)
    {
        var company = await companyService.GetCompanyByIdAsync(companyId);
        context.LogResponse(company);
        return company;
    }
    [HttpPost]
    public async Task<Response<string>> AddCompanyAsync(Company company)
    {
        var result = await companyService.AddCompanyAsync(company);
        context.LogResponse(result);
        return result;
    }
    [HttpPut]
    public async Task<Response<string>> UpdateCompanyAsync(Company company)
    {
        var result = await companyService.UpdateCompanyAsync(company);
        context.LogResponse(result);
        return result;
    }
    [HttpDelete]
    public async Task<Response<string>> DeleteCompanyAsync(int companyId)
    {
        var  result = await companyService.DeleteCompanyAsync(companyId);
        context.LogResponse(result);
        return result;
    }

}