public class TaskAssignment
{
    public int Id { get; set; }
    public int TaskItemId { get; set; }
    public TaskItem TaskItem { get; set; }

    public int AssignedToUserId { get; set; }
    public User AssignedToUser { get; set; }

    public int AssignedByUserId { get; set; }
    public User AssignedByUser { get; set; }

    public DateTime AssignedAt { get; set; }
    public string Comment { get; set; }
}
