using Microsoft.EntityFrameworkCore;
using TASK_7.DAL;
using TASK_7.DTOs;

namespace TASK_7.Repositories
{
    public class Repository : IRepository
    {
        private readonly AppDbContext _context;

        public Repository(AppDbContext context) {
            _context = context;
        }
        public async Task<IEnumerable<PCDto>> GetPcsAsync() { 
            return await _context.PCs.Select(
                pc => new PCDto
                {
                    Id = pc.Id,
                    Name = pc.Name,
                    Weight = pc.Weight,
                    Warranty = pc.Warranty,
                    CreatedAt = pc.CreatedAt,
                    Stock = pc.Stock
                }).ToListAsync();
        }
    }
}
