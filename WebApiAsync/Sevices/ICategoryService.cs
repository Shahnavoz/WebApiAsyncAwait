using WebApiAsync.Entities;
using WebApiAsync.Responses;

namespace WebApiAsync.Sevices;

public interface ICategoryService
{
     Task<List<Category>> GetCategoriesAsync();
     Task<Response<Category>> GetCategoryByIdAsync(int categoryId);
     Task<Response<string>> AddCategoryAsync(Category category);
     Task<Response<string>> UpdateCategoryAsync(Category category);
     Task<Response<string>> DeleteCategoryAsync(int categoryId);
}