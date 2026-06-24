using ASAInstitute.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASAInstitute.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public DepartmentsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var depts = await _db.Departments
            .Select(d => new {
                d.Id, d.Name, d.Code, d.HeadName,
                StudentCount = d.Students.Count(s => s.Status == "نشط")
            })
            .OrderBy(d => d.Name)
            .ToListAsync();

        return Ok(depts);
    }

    [HttpGet("subjects")]
    public async Task<IActionResult> GetSubjects([FromQuery] int? deptId, [FromQuery] string? studyYear)
    {
        var query = _db.Subjects.Include(s => s.Department).AsQueryable();
        if (deptId.HasValue)             query = query.Where(s => s.DeptId    == deptId);
        if (!string.IsNullOrEmpty(studyYear)) query = query.Where(s => s.StudyYear == studyYear);

        var subjects = await query
            .Select(s => new { s.Id, s.Name, s.Code, s.Credits, s.StudyYear, DeptName = s.Department!.Name })
            .OrderBy(s => s.Name)
            .ToListAsync();

        return Ok(subjects);
    }

    [HttpGet("teachers")]
    public async Task<IActionResult> GetTeachers([FromQuery] int? deptId)
    {
        var query = _db.Teachers.AsQueryable();
        if (deptId.HasValue) query = query.Where(t => t.DeptId == deptId);

        var teachers = await query
            .Select(t => new { t.Id, t.Name, t.Title, t.Email, t.Phone })
            .OrderBy(t => t.Name)
            .ToListAsync();

        return Ok(teachers);
    }
}
