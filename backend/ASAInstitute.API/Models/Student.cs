namespace ASAInstitute.API.Models;

public class Student
{
    public int Id { get; set; }
    public string StudentNo { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public DateOnly? BirthDate { get; set; }
    public string Gender { get; set; } = string.Empty;       // ذكر / أنثى
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public int DeptId { get; set; }
    public string StudyYear { get; set; } = string.Empty;    // الأولى / الثانية / الثالثة
    public string StudyType { get; set; } = "منتظم";
    public string Status { get; set; } = "نشط";
    public string? Gov { get; set; }
    public string? City { get; set; }
    public string? Address { get; set; }
    public DateOnly RegDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Department? Department { get; set; }
    public ICollection<Attendance> Attendances { get; set; } = [];
    public ICollection<Payment> Payments { get; set; } = [];
    public ICollection<Grade> Grades { get; set; } = [];

    // Computed
    public string FullName => $"{FirstName} {LastName}";
}
