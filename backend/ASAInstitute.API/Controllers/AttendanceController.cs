using ASAInstitute.API.Data;
using ASAInstitute.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASAInstitute.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendanceController : ControllerBase
{
    private readonly AppDbContext _db;
    public AttendanceController(AppDbContext db) => _db = db;

    // ── GET /api/attendance/sheet?subjectId=1&date=2026-06-24 ─
    [HttpGet("sheet")]
    public async Task<IActionResult> GetSheet([FromQuery] int subjectId, [FromQuery] DateOnly date)
    {
        var students = await _db.Students
            .Where(s => s.Status == "نشط")
            .Include(s => s.Department)
            .OrderBy(s => s.StudentNo)
            .ToListAsync();

        var existing = await _db.Attendances
            .Where(a => a.SubjectId == subjectId && a.Date == date)
            .ToDictionaryAsync(a => a.StudentId, a => a.Status);

        var sheet = students.Select(s => new {
            s.Id, s.StudentNo,
            FullName   = s.FirstName + " " + s.LastName,
            Department = s.Department?.Name,
            Status     = existing.GetValueOrDefault(s.Id, "غائب")
        });

        return Ok(sheet);
    }

    // ── POST /api/attendance/mark ─────────────────────────────
    [HttpPost("mark")]
    public async Task<IActionResult> Mark([FromBody] MarkAttendanceRequest req)
    {
        if (req.Records is null || req.Records.Count == 0)
            return BadRequest(new { message = "لا توجد سجلات" });

        foreach (var rec in req.Records)
        {
            var existing = await _db.Attendances
                .FirstOrDefaultAsync(a =>
                    a.StudentId == rec.StudentId &&
                    a.SubjectId == req.SubjectId &&
                    a.Date      == req.Date);

            if (existing is not null)
                existing.Status = rec.Status;
            else
                _db.Attendances.Add(new Attendance {
                    StudentId = rec.StudentId,
                    SubjectId = req.SubjectId,
                    Date      = req.Date,
                    Status    = rec.Status
                });
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "تم حفظ الحضور بنجاح", saved = req.Records.Count });
    }

    // ── GET /api/attendance/report ────────────────────────────
    [HttpGet("report")]
    public async Task<IActionResult> GetReport(
        [FromQuery] int?      deptId,
        [FromQuery] int?      subjectId,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate)
    {
        var query = _db.Attendances
            .Include(a => a.Student).ThenInclude(s => s!.Department)
            .Include(a => a.Subject)
            .AsQueryable();

        if (deptId.HasValue)
            query = query.Where(a => a.Student!.DeptId == deptId);
        if (subjectId.HasValue)
            query = query.Where(a => a.SubjectId == subjectId);
        if (fromDate.HasValue)
            query = query.Where(a => a.Date >= fromDate);
        if (toDate.HasValue)
            query = query.Where(a => a.Date <= toDate);

        var report = await query
            .GroupBy(a => new { a.StudentId, a.Student!.FirstName, a.Student.LastName, DeptName = a.Student.Department!.Name })
            .Select(g => new {
                StudentId      = g.Key.StudentId,
                FullName       = g.Key.FirstName + " " + g.Key.LastName,
                Department     = g.Key.DeptName,
                TotalSessions  = g.Count(),
                Present        = g.Count(a => a.Status == "حاضر"),
                Absent         = g.Count(a => a.Status == "غائب"),
                Excused        = g.Count(a => a.Status == "عذر"),
                AttendancePct  = g.Count() == 0 ? 0 :
                    Math.Round(g.Count(a => a.Status == "حاضر") * 100.0 / g.Count(), 1)
            })
            .OrderBy(r => r.AttendancePct)
            .ToListAsync();

        return Ok(report);
    }

    // ── GET /api/attendance/at-risk ───────────────────────────
    [HttpGet("at-risk")]
    public async Task<IActionResult> GetAtRisk([FromQuery] double threshold = 75.0)
    {
        var report = await _db.Attendances
            .Include(a => a.Student).ThenInclude(s => s!.Department)
            .GroupBy(a => new { a.StudentId, a.Student!.FirstName, a.Student.LastName, DeptName = a.Student.Department!.Name })
            .Select(g => new {
                FullName      = g.Key.FirstName + " " + g.Key.LastName,
                Department    = g.Key.DeptName,
                AttendancePct = g.Count() == 0 ? 0 :
                    Math.Round(g.Count(a => a.Status == "حاضر") * 100.0 / g.Count(), 1)
            })
            .Where(r => r.AttendancePct < threshold)
            .OrderBy(r => r.AttendancePct)
            .ToListAsync();

        return Ok(report);
    }
}

public record AttendanceRecord(int StudentId, string Status);
public record MarkAttendanceRequest(int SubjectId, DateOnly Date, List<AttendanceRecord> Records);
