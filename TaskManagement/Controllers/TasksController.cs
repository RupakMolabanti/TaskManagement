using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

[ApiController]
[Route("api/tasks")]
[Authorize] 
public class TasksController : ControllerBase
{
    private readonly ApplicationDbContext context;
    private readonly IMapper mapper;

    public TasksController(ApplicationDbContext context, IMapper mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    // GET: api/tasks?pageNumber=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasks(int pageNumber = 1, int pageSize = 10)
    {
        var tasks = await context.TaskItems
            .Include(t => t.Assignments)
            .Include(t => t.TaskTags)
                .ThenInclude(tt => tt.Tag)
            .AsNoTracking()
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(mapper.Map<IEnumerable<TaskDto>>(tasks));
    }

    // GET: api/tasks/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TaskDto>> GetTask(int id)
    {
        var task = await context.TaskItems
            .Include(t => t.Assignments)
            .Include(t => t.TaskTags)
                .ThenInclude(tt => tt.Tag)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null) return NotFound();

        return Ok(mapper.Map<TaskDto>(task));
    }

    // POST: api/tasks
    [HttpPost]
    public async Task<ActionResult<TaskDto>> CreateTask(TaskDto dto)
    {
        var task = mapper.Map<TaskItem>(dto);
        context.TaskItems.Add(task);
        await context.SaveChangesAsync();

        if (dto.TagIds != null && dto.TagIds.Any())
        {
            foreach (var tagId in dto.TagIds)
            {
                context.TaskTags.Add(new TaskTag { TaskItemId = task.Id, TagId = tagId });
            }
            await context.SaveChangesAsync();
        }

        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, mapper.Map<TaskDto>(task));
    }

    // PUT: api/tasks/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, TaskDto dto)
    {
        if (id != dto.Id) return BadRequest();

        var task = await context.TaskItems
            .Include(t => t.TaskTags)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null) return NotFound();

        // Update scalar properties
        task.Title = dto.Title;
        task.Description = dto.Description;
        task.ProjectId = dto.ProjectId;
        task.AssignedToUserId = dto.AssignedToUserId;
        task.Status = dto.Status;
        task.Priority = dto.Priority;

        // Update tags
        context.TaskTags.RemoveRange(task.TaskTags);
        if (dto.TagIds != null && dto.TagIds.Any())
        {
            task.TaskTags = dto.TagIds.Select(tagId => new TaskTag { TaskItemId = id, TagId = tagId }).ToList();
        }

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/tasks/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var task = await context.TaskItems.FindAsync(id);
        if (task == null) return NotFound();

        context.TaskItems.Remove(task);
        await context.SaveChangesAsync();

        return NoContent();
    }
}
