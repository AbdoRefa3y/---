namespace ASAInstitute.API.Models;

public class Grade
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public string Semester { get; set; } = "الفصل الأول 2025-2026";
    public decimal? Midterm { get; set; }     // /40
    public decimal? FinalExam { get; set; }   // /60
    public int? EnteredBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Computed (not stored in DB, calculated in C#)
    public decimal Total => (Midterm ?? 0) + (FinalExam ?? 0);
    public string GradeLetter => Total switch {
        >= 90 => "A",
        >= 80 => "B",
        >= 70 => "C",
        >= 60 => "D",
        _     => "F"
    };

    // Navigation
    public Student? Student { get; set; }
    public Subject? Subject { get; set; }
}
