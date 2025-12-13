

using Microsoft.EntityFrameworkCore;
using System;
using webDemo.Data;
using webDemo.Model;

namespace webDemo.Service;

public class MajorService : IMajorService
{
    private readonly AppDbContext _context;
    public MajorService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Major>> GetAllMajorAsync()
    {
        return await _context.majors.ToListAsync();
    }
    public Task<Major> CreateMajorAsync(Major major)
    {
        throw new NotImplementedException();
    }

    public Task DeleteMajorAsync(int Id)
    {
        throw new NotImplementedException();
    }


    public Task<Major?> GetMajorByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task UpdateMajorAsync(Major major)
    {
        throw new NotImplementedException();
    }
}