﻿using webDemo.Data;
using webDemo.Model;
using Microsoft.EntityFrameworkCore;
using demoWeb.Services;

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

    public async Task<Category?> GetCategoryByIdAsync(int Id)
    {
        return await _context.categories.FindAsync(Id);
    }

    public async Task CreateCategoryAsync(Category category)
    {
        _context.categories.Add(category);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCategoryAsync(Category category)
    {
        _context.categories.Update(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCategoryAsync(int Id)
    {
        var category = await _context.categories.FindAsync(Id);
        if (category != null)
        {
            _context.categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}