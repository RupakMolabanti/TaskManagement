public class UserDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public List<string> RoleNames { get; set; } = new();
    public UserProfileDto? Profile { get; set; }
}

public class UserProfileDto
{
    public string FullName { get; set; } = string.Empty;
}
