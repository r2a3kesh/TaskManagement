using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Model.Dto;
using TaskManagement.Repository;
using Model = TaskManagement.Model;

namespace TaskManagement.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskRepository _taskRepository;
        public TaskController(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetTaskAsync(Guid id)
        {
            var task = await _taskRepository.GetTaskAsync(id);
            if (task == null)
                return NotFound();
            var dto = new TaskResponseDto
            {
                Id = task.Id,
                Name = task.Name,
                Description = task.Description,
                DueDate = task.DueDate,
                ColumnId = task.ColumnId
            };
            return Ok(task);
        }
        
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateTaskDto request)
        {
            if (request == null)
            {
                return BadRequest("Request cannot be null");
            }

            if (string.IsNullOrEmpty(request.Name))
            {
                return BadRequest("Name cannot be null or empty");
            }
            
            var task = await _taskRepository.CreateTaskAsync(request.ColumnId, request.Name, request.Description, request.DueDate);
            var dto = new TaskResponseDto
            {
                Id = task.Id,
                Name = task.Name,
                Description = task.Description,
                DueDate = task.DueDate,
                ColumnId = task.ColumnId
            };
            return Ok(dto);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update(Guid id,[FromBody] UpdateTaskDto request)
        {
            var existing = await _taskRepository.GetTaskAsync(id);
            if (existing == null) 
                return NotFound();
            existing.Name = request.Name;
            existing.Description = request.Description;
            existing.DueDate = request.DueDate;
            existing.IsFavourite = request.IsFavourite;
            var updated = await _taskRepository.UpdateTaskAsync(existing);
            return Ok(updated); 
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _taskRepository.DeleteTaskAsync(id);
            return ok ? NoContent() : NotFound();
        }

        [HttpPost("{id}/move")]
        public async Task<IActionResult> Move(Guid id, [FromBody] MoveDto dto)
        {
            await _taskRepository.UpdateStatusAsync(id, dto.TargetColumnId);
            return Ok();
        }
    }
}
