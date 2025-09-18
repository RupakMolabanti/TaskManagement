using System.ComponentModel.DataAnnotations;

public class RegisterDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string RoleName { get; set; } = string.Empty;
    public UserProfileDto Profile { get; set; } = new UserProfileDto();
}
