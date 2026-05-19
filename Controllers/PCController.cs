using Microsoft.AspNetCore.Mvc;
using TASK_7.DTOs;
using TASK_7.Services;
using TASK_7.Exceptions;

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
        public async Task<ActionResult<IEnumerable<PCDto>>> GetPCsAsync()
        {
            return Ok(await _service.GetPCsAsync());
        }

        [HttpGet("{id:int}/components")]
        public async Task<ActionResult<IEnumerable<PCComponentDto>>> GetPCComponentsAsync(int id)
        {
            try
            {
                var PCComponents = await _service.GetPCComponentsAsync(id);
                return Ok(PCComponents);
            }
            catch (NotFoundException e)
            {
                return NotFound(e.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<PCDto>> AddPCAsync([FromBody] AddPCDto addRequest)
        {
            var PC = await _service.AddPCAsync(addRequest);
            return CreatedAtAction(nameof(GetPCsAsync), new { PC.Id }, PC);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<PCDto>> UpdatePCAsync(int id, [FromBody] UpdatePCDto updateRequest)
        {
            try
            {
                var PC = await _service.UpdatePCAsync(id, updateRequest);
                return Ok(PC);
            }
            catch (NotFoundException e)
            {
                return NotFound(e.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeletePCAsync(int id)
        {
            try
            {
                await _service.DeletePCAsync(id);
                return NoContent();
            }
            catch (NotFoundException e)
            {
                return NotFound(e.Message);
            }
        }
    }
}
