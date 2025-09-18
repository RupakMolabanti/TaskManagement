using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/tags")]
[Authorize(Roles = "Admin,Manager")] 
public class TagsController : ControllerBase
{
    private readonly ApplicationDbContext context;
    private readonly IMapper mapper;

    public TagsController(ApplicationDbContext context, IMapper mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    // GET: api/tags?pageNumber=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TagDto>>> GetTags(int pageNumber = 1, int pageSize = 10)
    {
        var tags = await context.Tags
            .AsNoTracking()
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(mapper.Map<IEnumerable<TagDto>>(tags));
    }

    // GET: api/tags/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TagDto>> GetTag(int id)
    {
        var tag = await context.Tags
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tag == null) return NotFound();

        return Ok(mapper.Map<TagDto>(tag));
    }

    // POST: api/tags
    [HttpPost]
    public async Task<ActionResult<TagDto>> CreateTag(TagDto dto)
    {
        var tag = mapper.Map<Tag>(dto);
        context.Tags.Add(tag);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTag), new { id = tag.Id }, mapper.Map<TagDto>(tag));
    }

    // PUT: api/tags/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTag(int id, TagDto dto)
    {
        if (id != dto.Id) return BadRequest();

        var tag = await context.Tags.FindAsync(id);
        if (tag == null) return NotFound();

        tag.Name = dto.Name;
        tag.ColorHex = dto.ColorHex;

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/tags/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTag(int id)
    {
        var tag = await context.Tags.FindAsync(id);
        if (tag == null) return NotFound();

        context.Tags.Remove(tag);
        await context.SaveChangesAsync();

        return NoContent();
    }
}
