namespace ASAInstitute.API.Models;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? HeadName { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<Subject> Subjects { get; set; } = [];
}
