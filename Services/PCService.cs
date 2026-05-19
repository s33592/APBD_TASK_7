using TASK_7.Repositories;
using TASK_7.DTOs;

namespace TASK_7.Services
{
    public class PCService : IPCService
    {
        private readonly IRepository _repository;

        public PCService(IRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<PCDto>> GetPCsAsync()
        {
            return await _repository.GetPCsAsync();
        }

        public async Task<IEnumerable<PCComponentDto>> GetPCComponentsAsync(int id) { 
            return await _repository.GetPCComponentsAsync(id);
        }

        public async Task<PCDto> AddPCAsync(AddPCDto addRequest) { 
            return await _repository.AddPCAsync(addRequest);
        }

        public async Task<PCDto> UpdatePCAsync(int id, UpdatePCDto updateRequest)
        {
            return await _repository.UpdatePCAsync(id, updateRequest);
        }

        public async Task DeletePCAsync(int id)
        {
            await _repository.DeletePCAsync(id);
        } 
    }
}
