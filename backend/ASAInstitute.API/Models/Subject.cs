namespace ASAInstitute.API.Models;

public class Subject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int DeptId { get; set; }
    public string StudyYear { get; set; } = string.Empty;
    public int Credits { get; set; } = 3;
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Department? Department { get; set; }
    public ICollection<Schedule> Schedules { get; set; } = [];
    public ICollection<Attendance> Attendances { get; set; } = [];
    public ICollection<Grade> Grades { get; set; } = [];
}
