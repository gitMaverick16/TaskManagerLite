using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagerLite.DTOs;
using TaskManagerLite.Services;

namespace TaskManagerLite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            string userId = "2b3e1fe0-ce1f-462c-a3f8-e3117b6b0b81"; // 🔹 Esto debería venir del JWT (User.Claims)
            var tasks = await _taskService.GetAllAsync(userId);
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            string userId = "2b3e1fe0-ce1f-462c-a3f8-e3117b6b0b81";
            var task = await _taskService.GetByIdAsync(id, userId);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TaskCreateDto dto)
        {
            string userId = "2b3e1fe0-ce1f-462c-a3f8-e3117b6b0b81";
            var task = await _taskService.CreateAsync(dto, userId);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TaskUpdateDto dto)
        {
            string userId = "2b3e1fe0-ce1f-462c-a3f8-e3117b6b0b81";
            var task = await _taskService.UpdateAsync(id, dto, userId);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            string userId = "2b3e1fe0-ce1f-462c-a3f8-e3117b6b0b81";
            var deleted = await _taskService.DeleteAsync(id, userId);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
