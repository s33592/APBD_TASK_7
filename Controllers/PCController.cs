using Microsoft.AspNetCore.Mvc;
using TASK_7.DTOs;
using TASK_7.Services;

namespace TASK_7.Controllers
{
    [ApiController]
    [Route("api/pcs")]
    public class PCController : ControllerBase
    {
        private readonly IPCService _service;
        public PCController(IPCService service)
        {
            _service = service; 
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PCDto>>> GetPCsAsync() {
            return Ok(await _service.GetPCsAsync());
        }
    }
}
