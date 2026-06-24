namespace ASAInstitute.API.Models;

public class Teacher
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Title { get; set; }    // د. / م.
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int? DeptId { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Department? Department { get; set; }
    public ICollection<Schedule> Schedules { get; set; } = [];
}
