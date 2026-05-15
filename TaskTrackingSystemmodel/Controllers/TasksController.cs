using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTrackingSystem.Data;
using TaskTrackingSystem;
using TaskTrackingSystemmodel.model;

namespace TaskTrackingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL TASKS
        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            var tasks = await _context.TasksDB.ToListAsync();

            return Ok(tasks);
        }

        // GET TASK BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            var task = await _context.TasksDB.FindAsync(id);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        // CREATE TASK
        [HttpPost]
        public async Task<IActionResult> CreateTask(TaskItem task)
        {
            _context.TasksDB.Add(task);

            await _context.SaveChangesAsync();

            return Ok(task);
        }

        // UPDATE TASK
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, TaskItem task)
        {
            if (id != task.Id)
                return BadRequest();

            _context.Entry(task).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return Ok(task);
        }

        // DELETE TASK
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.TasksDB.FindAsync(id);

            if (task == null)
                return NotFound();

            _context.TasksDB.Remove(task);

            await _context.SaveChangesAsync();

            return Ok("Task Deleted");
        }
    }
}