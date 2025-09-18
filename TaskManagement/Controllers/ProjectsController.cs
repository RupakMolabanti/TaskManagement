using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

[ApiController]
[Route("api/projects")]
[Authorize(Roles = "Admin,Manager")] // Only Admin and Manager can manage projects
public class ProjectsController : ControllerBase
{
    private readonly ApplicationDbContext context;
    private readonly IMapper mapper;

    public ProjectsController(ApplicationDbContext context, IMapper mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    // GET: api/projects?pageNumber=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectDto>>> GetProjects(int pageNumber = 1, int pageSize = 10)
    {
        var projects = await context.Projects
            .Include(p => p.Members)
            .ThenInclude(pm => pm.User)
            .AsNoTracking()
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(mapper.Map<IEnumerable<ProjectDto>>(projects));
    }

    // GET: api/projects/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDto>> GetProject(int id)
    {
        var project = await context.Projects
            .Include(p => p.Members)
            .ThenInclude(pm => pm.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project == null) return NotFound();

        return Ok(mapper.Map<ProjectDto>(project));
    }

    // POST: api/projects
    [HttpPost]
    public async Task<ActionResult<ProjectDto>> CreateProject(ProjectDto dto)
    {
        var project = new Project
        {
            Name = dto.Name,
            Description = dto.Description,
            OwnerId = dto.OwnerId
        };

        // Add members if any
        if (dto.MemberIds != null)
        {
            project.Members = dto.MemberIds
                .Select(userId => new ProjectMember { UserId = userId })
                .ToList();
        }

        context.Projects.Add(project);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProject), new { id = project.Id }, mapper.Map<ProjectDto>(project));
    }

    // PUT: api/projects/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(int id, ProjectDto dto)
    {
        if (id != dto.Id) return BadRequest();

        var project = await context.Projects
            .Include(p => p.Members)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project == null) return NotFound();

        project.Name = dto.Name;
        project.Description = dto.Description;
        project.OwnerId = dto.OwnerId;

        // Update members - simple replace approach
        if (dto.MemberIds != null)
        {
            // Remove existing members
            context.ProjectMembers.RemoveRange(project.Members);

            // Add new members
            project.Members = dto.MemberIds
                .Select(userId => new ProjectMember { ProjectId = id, UserId = userId })
                .ToList();
        }

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/projects/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var project = await context.Projects.FindAsync(id);
        if (project == null) return NotFound();

        context.Projects.Remove(project);
        await context.SaveChangesAsync();

        return NoContent();
    }
}
