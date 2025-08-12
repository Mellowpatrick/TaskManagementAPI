using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.models;

namespace TaskManagementAPI.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
        public class TasksController : ControllerBase
        {
            private readonly TaskDbContext _db;
            public TasksController(TaskDbContext db) => _db = db;

            [HttpGet]
            public async Task<IActionResult> GetAll([FromQuery] bool? completed)
            {
                var query = _db.Tasks.Include(t => t.Category).AsQueryable();
                if (completed.HasValue)
                    query = query.Where(t => t.IsCompleted == completed);
                return Ok(await query.ToListAsync());
            }

            [HttpGet("byCategory/{categoryId}")]
            public async Task<IActionResult> GetByCategory(int categoryId)
            {
                var tasks = await _db.Tasks.Where(t => t.CategoryId == categoryId).ToListAsync();
                return Ok(tasks);
            }

            [HttpPost]
            public async Task<IActionResult> Create([FromBody] TaskItem task)
            {
                _db.Tasks.Add(task);
                await _db.SaveChangesAsync();
                return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
            }

            [HttpPut("{id}/complete")]
            public async Task<IActionResult> MarkComplete(int id)
            {
                var task = await _db.Tasks.FindAsync(id);
                if (task == null) return NotFound();
                task.IsCompleted = true;
                await _db.SaveChangesAsync();
                return NoContent();
            }
        }
    }

