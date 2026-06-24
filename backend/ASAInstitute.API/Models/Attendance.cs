namespace ASAInstitute.API.Models;

public class Attendance
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public DateOnly Date { get; set; }
    public string Status { get; set; } = "حاضر";   // حاضر / غائب / عذر
    public int? NotedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Student? Student { get; set; }
    public Subject? Subject { get; set; }
}
