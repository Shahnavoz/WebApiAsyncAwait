using WebApiAsync.Entities;
using WebApiAsync.Responses;

namespace WebApiAsync.Sevices;

public interface IUserService
{
    Task<List<User>> GetUsersAsync();
    Task<Response<User>> GetUserByIdAsync(int Id);
    Task<Response<string>> AddUserAsync(User user);
    Task<Response<string>> UpdateUserAsync(User user);
    Task<Response<string>> DeleteUserAsync(int userId);
    
}