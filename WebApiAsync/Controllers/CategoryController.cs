using Microsoft.AspNetCore.Mvc;
using WebApiAsync.Data;
using WebApiAsync.Entities;
using WebApiAsync.Responses;
using WebApiAsync.Sevices;

namespace WebApiAsync.Controllers;
[ApiController]
[Route("/api/[controller]")]
public class CategoryController(ICategoryService categoryService,ApplicationDbContext _context):ControllerBase
{
    [HttpGet("GetAllCategories")]
    public async Task<List<Category>> GetCategoriesAsync()
    {
        var result = await categoryService.GetCategoriesAsync();
        _context.LogResponse(result);
        return result;
    }

    [HttpGet]
    public async Task<Response<Category>> GetCategoryByIdAsync(int categoryId)
    {
        var result = await categoryService.GetCategoryByIdAsync(categoryId);
        _context.LogResponse(result);
        return result;
        
    }

    [HttpPost]
    public async Task<Response<string>> AddCategoryAsync(Category category)
    {
        var result = await categoryService.AddCategoryAsync(category);
        _context.LogResponse(result);
        return result;
        
    }

    [HttpPut]
    public async Task<Response<string>> UpdateCategoryAsync(Category category)
    {
        var result = await categoryService.UpdateCategoryAsync(category);
        _context.LogResponse(result);
        return result;
    }

    [HttpDelete]
    public async Task<Response<string>> DeleteCategoryAsync(int categoryId)
    {
        var result = await categoryService.DeleteCategoryAsync(categoryId);
        _context.LogResponse(result);
        return result;
    }

    
    
}