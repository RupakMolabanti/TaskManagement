public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }

    public int ProjectId { get; set; }
    public Project Project { get; set; }

    public int? AssignedToUserId { get; set; }
    public User AssignedToUser { get; set; }

    public string Status { get; set; }
    public string Priority { get; set; }

    public ICollection<TaskAssignment> Assignments { get; set; } = new List<TaskAssignment>();
    public ICollection<TaskTag> TaskTags { get; set; } = new List<TaskTag>();
}
