using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.DTO;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Enums;
using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(TaskCreateRequest request, CancellationToken ct)
        {
            var result = await _taskService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] TaskStatus? status,
            [FromQuery] Priority? priority,
            [FromQuery] Guid? userId,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10,
            CancellationToken ct = default)
        {
            var (items, total) = await _taskService.GetAllAsync(status, priority, userId, page, size, ct);
            return Ok(new { Total = total, Page = page, Size = size, Data = items });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            // Implementação simplificada para o exemplo
            return Ok();
        }

        /*[HttpGet("user/{userId}/summary")]
        public async Task<IActionResult> GetSummary(Guid userId, CancellationToken ct)
        {
            var summary = await _taskService.GetUserSummaryAsync(userId, ct);
            return Ok(summary);
        }*/
    }
}
