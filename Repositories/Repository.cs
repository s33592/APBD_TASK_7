using Microsoft.EntityFrameworkCore;
using TASK_7.DAL;
using TASK_7.DTOs;
using TASK_7.Exceptions;
using TASK_7.Models;

namespace TASK_7.Repositories
{
    public class Repository : IRepository
    {
        private readonly AppDbContext _context;

        public Repository(AppDbContext context) {
            _context = context;
        }
        public async Task<IEnumerable<PCDto>> GetPCsAsync() { 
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

        public async Task<IEnumerable<PCComponentDto>> GetPCComponentsAsync(int id) {
            var PC = await _context.PCs.Where(pc => pc.Id == id).FirstOrDefaultAsync();

            if (PC == null)
                throw new NotFoundException($"PC with id = {id} not found");

            var Components = await _context.PCComponents
                .Where(pcc => pcc.PCId == id)
                .Join(_context.Components,
                      pcc => pcc.ComponentCode,
                      c => c.Code,
                      (pcc, c) => new { PCComponent = pcc, Component = c })
                .Join(_context.ComponentTypes,
                      p => p.Component.ComponentTypesId,
                      ct => ct.Id,
                      (p, ct) => new { p.PCComponent, p.Component, ComponentType = ct })
                .Join(_context.ComponentManufacturers,
                      p => p.Component.ComponentManufacturersId,
                      m => m.Id,
                      (p, m) => new { p.PCComponent, p.Component, p.ComponentType, ComponentManufacturer = m })
                .Select(p => new PCComponentDto
                {
                    Code = p.Component.Code,
                    Name = p.Component.Name,
                    Type = p.ComponentType.Name,
                    Description = p.Component.Description,
                    Manufacturer = p.ComponentManufacturer.Abbreviation,
                    Amount = p.PCComponent.Amount
                }).ToListAsync();

            return Components;
        }

        public async Task<PCDto> AddPCAsync(AddPCDto addRequest) {
            var PC = new PC
            {
                Name = addRequest.Name,
                Weight = addRequest.Weight,
                Warranty = addRequest.Warranty,
                CreatedAt = addRequest.CreatedAt,
                Stock = addRequest.Stock
            };

            _context.PCs.Add(PC);
            await _context.SaveChangesAsync();

            return new PCDto
            {
                Id = PC.Id,
                Name = PC.Name,
                Weight = PC.Weight,
                Warranty = PC.Warranty,
                CreatedAt = PC.CreatedAt,
                Stock = PC.Stock
             };
        }

        public async Task<PCDto> UpdatePCAsync(int id, UpdatePCDto updateRequest) { 
            var PC = await _context.PCs.Where(pc => pc.Id == id).FirstOrDefaultAsync();

            if(PC == null)
                throw new NotFoundException($"PC with id = {id} not found");

            PC.Name = updateRequest.Name ?? PC.Name;
            PC.Weight = updateRequest.Weight ?? PC.Weight;
            PC.Warranty = updateRequest.Warranty ?? PC.Warranty;
            PC.CreatedAt = updateRequest.CreatedAt ?? PC.CreatedAt;
            PC.Stock = updateRequest.Stock ?? PC.Stock;

            await _context.SaveChangesAsync();

            return new PCDto
            {
                Id = PC.Id,
                Name = PC.Name,
                Weight = PC.Weight,
                Warranty = PC.Warranty,
                CreatedAt = PC.CreatedAt,
                Stock = PC.Stock
            };
        }

        public async Task DeletePCAsync(int id) 
        {
            var PC = await _context.PCs.Where(pc => pc.Id == id).FirstOrDefaultAsync();

            if (PC == null)
                throw new NotFoundException($"PC with id = {id} not found");
             
            _context.PCs.Remove(PC);
            await _context.SaveChangesAsync();
        }
    }
}
