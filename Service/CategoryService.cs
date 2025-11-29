using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using webDemo.Data;
using webDemo.Model;

namespace webDemo.Service;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Category>> GetAllCategoryAsync()
    {
        return await _context.categories.ToListAsync();
    }

    public Task<Category?> GetCategoryByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Category> CreateCategoryAsync(Category category)
    {
        throw new NotImplementedException();
    }

    public Task UpdateCategoryAsync(Category category)
    {
        throw new NotImplementedException();
    }

    public Task DeleteCategoryAsync(int Id)
    {
        throw new NotImplementedException();
    }
}