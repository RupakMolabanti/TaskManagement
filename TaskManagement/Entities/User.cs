using Microsoft.AspNetCore.Identity;

public class User : IdentityUser<int>
{
    public UserProfile? Profile { get; set; }
    public ICollection<Project> ProjectsOwned { get; set; } = new List<Project>();
    public ICollection<ProjectMember> ProjectMemberships { get; set; } = new List<ProjectMember>();
    public ICollection<TaskAssignment> TaskAssignments { get; set; } = new List<TaskAssignment>();
}
