using Microsoft.AspNetCore.Mvc;
using TASK_7.DTOs;

namespace TASK_7.Repositories
{
    public interface IRepository
    {
        Task<IEnumerable<PCDto>> GetPCsAsync();

        Task<IEnumerable<PCComponentDto>> GetPCComponentsAsync(int id);

        Task<PCDto> AddPCAsync(AddPCDto addRequest);

        Task<PCDto> UpdatePCAsync(int id, UpdatePCDto updateRequest);

        Task DeletePCAsync(int id);
    }
}
