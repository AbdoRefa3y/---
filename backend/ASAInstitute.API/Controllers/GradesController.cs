using ASAInstitute.API.Data;
using ASAInstitute.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASAInstitute.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradesController : ControllerBase
{
    private readonly AppDbContext _db;
    public GradesController(AppDbContext db) => _db = db;

    // ── GET /api/grades?subjectId=1&semester=... ──────────────
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int?    subjectId,
        [FromQuery] int?    studentId,
        [FromQuery] string? semester,
        [FromQuery] int?    deptId)
    {
        var query = _db.Grades
            .Include(g => g.Student).ThenInclude(s => s!.Department)
            .Include(g => g.Subject)
            .AsQueryable();

        if (subjectId.HasValue) query = query.Where(g => g.SubjectId  == subjectId);
        if (studentId.HasValue) query = query.Where(g => g.StudentId  == studentId);
        if (!string.IsNullOrEmpty(semester)) query = query.Where(g => g.Semester == semester);
        if (deptId.HasValue)    query = query.Where(g => g.Student!.DeptId == deptId);

        var data = await query
            .OrderByDescending(g => g.Midterm + g.FinalExam)
            .Select(g => new {
                g.Id, g.StudentId, g.SubjectId, g.Semester,
                StudentName  = g.Student!.FirstName + " " + g.Student.LastName,
                StudentNo    = g.Student.StudentNo,
                Department   = g.Student.Department!.Name,
                SubjectName  = g.Subject!.Name,
                g.Midterm, g.FinalExam,
                Total        = (g.Midterm ?? 0) + (g.FinalExam ?? 0),
                GradeLetter  = GetLetter((g.Midterm ?? 0) + (g.FinalExam ?? 0))
            })
            .ToListAsync();

        return Ok(data);
    }

    // ── GET /api/grades/stats?subjectId=1 ────────────────────
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(
        [FromQuery] int?    subjectId,
        [FromQuery] string? semester)
    {
        var query = _db.Grades.AsQueryable();
        if (subjectId.HasValue) query = query.Where(g => g.SubjectId == subjectId);
        if (!string.IsNullOrEmpty(semester)) query = query.Where(g => g.Semester == semester);

        var grades = await query
            .Select(g => (g.Midterm ?? 0) + (g.FinalExam ?? 0))
            .ToListAsync();

        if (!grades.Any()) return Ok(new { Average = 0, PassRate = 0, Count = 0 });

        return Ok(new {
            Average  = Math.Round(grades.Average(), 1),
            PassRate = Math.Round(grades.Count(t => t >= 60) * 100.0 / grades.Count, 1),
            Count    = grades.Count,
            A        = grades.Count(t => t >= 90),
            B        = grades.Count(t => t >= 80 && t < 90),
            C        = grades.Count(t => t >= 70 && t < 80),
            D        = grades.Count(t => t >= 60 && t < 70),
            F        = grades.Count(t => t < 60),
        });
    }

    // ── GET /api/grades/{id} ──────────────────────────────────
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var grade = await _db.Grades
            .Include(g => g.Student)
            .Include(g => g.Subject)
            .Where(g => g.Id == id)
            .Select(g => new {
                g.Id, g.StudentId, g.SubjectId, g.Semester,
                StudentName = g.Student!.FirstName + " " + g.Student.LastName,
                SubjectName = g.Subject!.Name,
                g.Midterm, g.FinalExam,
                Total       = (g.Midterm ?? 0) + (g.FinalExam ?? 0),
                GradeLetter = GetLetter((g.Midterm ?? 0) + (g.FinalExam ?? 0))
            })
            .FirstOrDefaultAsync();

        return grade is null ? NotFound(new { message = "الدرجة غير موجودة" }) : Ok(grade);
    }

    // ── POST /api/grades ──────────────────────────────────────
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] GradeRequest req)
    {
        // UPSERT — لو موجود يعدّل، لو مش موجود ينشئ
        var existing = await _db.Grades.FirstOrDefaultAsync(g =>
            g.StudentId == req.StudentId &&
            g.SubjectId == req.SubjectId &&
            g.Semester  == req.Semester);

        if (existing is not null)
        {
            existing.Midterm   = req.Midterm;
            existing.FinalExam = req.FinalExam;
            await _db.SaveChangesAsync();
            return Ok(new { existing.Id, message = "تم تحديث الدرجة" });
        }

        var grade = new Grade {
            StudentId = req.StudentId,
            SubjectId = req.SubjectId,
            Semester  = req.Semester ?? "الفصل الأول 2025-2026",
            Midterm   = req.Midterm,
            FinalExam = req.FinalExam,
        };

        _db.Grades.Add(grade);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = grade.Id },
            new { grade.Id, message = "تم حفظ الدرجة بنجاح" });
    }

    // ── POST /api/grades/bulk ─────────────────────────────────
    [HttpPost("bulk")]
    public async Task<IActionResult> BulkSave([FromBody] List<GradeRequest> requests)
    {
        var saved = 0;
        foreach (var req in requests)
        {
            var existing = await _db.Grades.FirstOrDefaultAsync(g =>
                g.StudentId == req.StudentId &&
                g.SubjectId == req.SubjectId &&
                g.Semester  == req.Semester);

            if (existing is not null)
            {
                existing.Midterm   = req.Midterm;
                existing.FinalExam = req.FinalExam;
            }
            else
            {
                _db.Grades.Add(new Grade {
                    StudentId = req.StudentId,
                    SubjectId = req.SubjectId,
                    Semester  = req.Semester ?? "الفصل الأول 2025-2026",
                    Midterm   = req.Midterm,
                    FinalExam = req.FinalExam,
                });
            }
            saved++;
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "تم حفظ الدرجات بنجاح", saved });
    }

    // ── DELETE /api/grades/{id} ───────────────────────────────
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var grade = await _db.Grades.FindAsync(id);
        if (grade is null) return NotFound(new { message = "الدرجة غير موجودة" });

        _db.Grades.Remove(grade);
        await _db.SaveChangesAsync();
        return Ok(new { message = "تم الحذف بنجاح" });
    }

    // ── Helper ────────────────────────────────────────────────
    private static string GetLetter(decimal total) => total switch {
        >= 90 => "A", >= 80 => "B", >= 70 => "C", >= 60 => "D", _ => "F"
    };
}

public record GradeRequest(
    int      StudentId,
    int      SubjectId,
    string?  Semester,
    decimal? Midterm,
    decimal? FinalExam
);
