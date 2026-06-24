namespace ASAInstitute.API.Models;

public class Schedule
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public int TeacherId { get; set; }
    public int DeptId { get; set; }
    public string StudyYear { get; set; } = string.Empty;
    public string DayOfWeek { get; set; } = string.Empty;
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string? Room { get; set; }
    public string LectureType { get; set; } = "نظري";
    public string Semester { get; set; } = "الفصل الأول 2025-2026";
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Subject? Subject { get; set; }
    public Teacher? Teacher { get; set; }
    public Department? Department { get; set; }
}
