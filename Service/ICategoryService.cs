using System.Collections.Generic;
using System.Threading.Tasks;
using webDemo.Model;

namespace webDemo.Service;

public interface ICategoryService
{
    Task<List<Category>> GetAllCategoryAsync();
    Task<Category?> GetCategoryByIdAsync(int id);
    Task<Category> CreateCategoryAsync(Category category);
    Task UpdateCategoryAsync(Category category);
    Task DeleteCategoryAsync(int Id);
}