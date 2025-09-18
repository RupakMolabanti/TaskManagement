using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<User> userManager;
    private readonly SignInManager<User> signInManager;
    private readonly JwtService jwtService;
    private readonly IMapper mapper;
    private readonly ILogger<AuthController> logger;

    public AuthController(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        JwtService jwtService,
        IMapper mapper,
        ILogger<AuthController> logger)
    {
        this.userManager = userManager;
        this.signInManager = signInManager;
        this.jwtService = jwtService;
        this.mapper = mapper;
        this.logger = logger;
    }

    // POST: api/auth/register
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (await userManager.FindByEmailAsync(dto.Email) != null)
            return BadRequest("Email is already in use.");

        var user = new User
        {
            UserName = dto.Email,
            Email = dto.Email,
            Profile = new UserProfile
            {
                FullName = dto.Profile.FullName
            }
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        await userManager.AddToRoleAsync(user, dto.RoleName);

        var userDto = mapper.Map<UserDto>(user);
        userDto.RoleNames = new List<string> { dto.RoleName };
        userDto.FullName = user.Profile.FullName;

        return CreatedAtAction(nameof(Register), new { id = user.Id }, userDto);
    }

    // POST: api/auth/login
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return Unauthorized("Invalid credentials");

        var result = await signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: false);
        if (!result.Succeeded)
            return Unauthorized("Invalid credentials");

        var roles = await userManager.GetRolesAsync(user);
        var token = jwtService.GenerateToken(user, roles);

        return Ok(new
        {
            Token = token,
            User = new
            {
                user.Id,
                user.Email,
                user.UserName,
                FullName = user.Profile?.FullName,
                Roles = roles
            }
        });
    }
}
