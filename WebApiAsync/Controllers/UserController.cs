using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using WebApiAsync.Data;
using WebApiAsync.Entities;
using WebApiAsync.Responses;
using WebApiAsync.Sevices;

namespace WebApiAsync.Controllers;
[ApiController]
[Route("/api/[controller]")]
public class UserController(IUserService userService,ApplicationDbContext _context):ControllerBase
{
    [HttpGet("All Users")]
    public async Task<List<User>> GetAllUsersAsync()
    {
        var users= await userService.GetUsersAsync();
        _context.LogResponse(users);
        return users;
    }
    [HttpGet]
    public async Task<Response<User>> GetUserByIdAsync(int id)
    {
        var user = await userService.GetUserByIdAsync(id);
        _context.LogResponse(user);
        return user;
    }
    [HttpPost]
    public async Task<Response<string>> AddUserAsync(User user)
    {
        
        var result = await userService.AddUserAsync(user);
        _context.LogResponse(result);
        return result;
    }
    [HttpPut]
    public async Task<Response<string>> UpdateUserAsync(User user)
    {
        var result = await userService.UpdateUserAsync(user);
        _context.LogResponse(result);
        return result;
    }
    [HttpDelete]
    public async Task<Response<string>> DeleteUserAsync(int id)
    {
        var result = await userService.DeleteUserAsync(id);
        _context.LogResponse(result);
        return result;
    }

    
    
}