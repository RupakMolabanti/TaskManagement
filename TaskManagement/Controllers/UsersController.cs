using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext context;
    private readonly IMapper mapper;
    private readonly UserManager<User> userManager;

    public UsersController(
        ApplicationDbContext context,
        IMapper mapper,
        UserManager<User> userManager)
    {
        this.context = context;
        this.mapper = mapper;
        this.userManager = userManager;
    }

    // GET: api/users?pageNumber=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers(int pageNumber = 1, int pageSize = 10)
    {
        var users = await context.Users
            .Include(u => u.Profile)
            .AsNoTracking()
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // Fetch roles for each user
        var userDtos = new List<UserDto>();
        foreach (var user in users)
        {
            var dto = mapper.Map<UserDto>(user);
            var roles = await userManager.GetRolesAsync(user);
            dto.RoleNames = roles.ToList();
            userDtos.Add(dto);
        }

        return Ok(userDtos);
    }

    // GET: api/users/5
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        var user = await context.Users
            .Include(u => u.Profile)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null) return NotFound();

        var dto = mapper.Map<UserDto>(user);
        var roles = await userManager.GetRolesAsync(user);
        dto.RoleNames = roles.ToList();

        return Ok(dto);
    }

    // POST: api/users
    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser(RegisterDto dto)
    {
        if (await userManager.FindByEmailAsync(dto.Email) != null)
            return BadRequest("Email already exists.");

        var user = new User
        {
            Email = dto.Email,
            UserName = dto.Email,
            Profile = new UserProfile { FullName = dto.Profile.FullName }
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        await userManager.AddToRoleAsync(user, dto.RoleName);

        var created = mapper.Map<UserDto>(user);
        created.RoleNames = new List<string> { dto.RoleName };

        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, created);
    }

    // PUT: api/users/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, UserDto dto)
    {
        if (id != dto.Id) return BadRequest();

        var user = await userManager.FindByIdAsync(id.ToString());
        if (user == null) return NotFound();

        // Update email if changed
        user.Email = dto.Email;
        user.UserName = dto.Email;

        // Update profile
        var profile = await context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == id);
        if (profile != null && dto.Profile != null)
        {
            profile.FullName = dto.Profile.FullName;
        }

        // Update roles if changed
        var currentRoles = await userManager.GetRolesAsync(user);
        if (!currentRoles.SequenceEqual(dto.RoleNames))
        {
            await userManager.RemoveFromRolesAsync(user, currentRoles);
            await userManager.AddToRolesAsync(user, dto.RoleNames);
        }

        await userManager.UpdateAsync(user);
        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/users/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user == null) return NotFound();

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return NoContent();
    }
}
