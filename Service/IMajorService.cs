using System.Collections.Generic;
using System.Threading.Tasks;
using webDemo.Model;

namespace webDemo.Service;

public interface IMajorService
{
    Task<List<Major>> GetAllMajorAsync();
    Task<Major?> GetMajorByIdAsync(int id);
    Task<Major> CreateMajorAsync(Major major);
    Task UpdateMajorAsync(Major major);
    Task DeleteMajorAsync(int Id);
}