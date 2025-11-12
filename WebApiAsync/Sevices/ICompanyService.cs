using WebApiAsync.Entities;
using WebApiAsync.Responses;

namespace WebApiAsync.Sevices;

public interface ICompanyService
{
    Task<List<Company>> GetCompaniesAsync();
    Task<Response<Company>> GetCompanyByIdAsync(int companyId);
    Task<Response<string>> AddCompanyAsync(Company company);
    Task<Response<string>> UpdateCompanyAsync(Company company);
    Task<Response<string>> DeleteCompanyAsync(int companyId);
}