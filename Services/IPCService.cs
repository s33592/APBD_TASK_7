using Microsoft.AspNetCore.Mvc;
using TASK_7.DTOs;

namespace TASK_7.Services
{
    public interface IPCService
    {
        Task<IEnumerable<PCDto>> GetPCsAsync();

        Task<IEnumerable<PCComponentDto>> GetPCComponentsAsync(int id);

        Task<PCDto> AddPCAsync(AddPCDto pc);
    }
}
