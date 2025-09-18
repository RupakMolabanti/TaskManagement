using System.ComponentModel.DataAnnotations;

public class UserProfile
{
    [Key]
    public int UserId { get; set; }
    public string FullName { get; set; }
    public User User { get; set; }
}
