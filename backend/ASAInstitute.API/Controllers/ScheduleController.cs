using ASAInstitute.API.Data;
using ASAInstitute.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASAInstitute.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScheduleController : ControllerBase
{
    private readonly AppDbContext _db;
    private static readonly string[] Days =
        ["السبت","الأحد","الاثنين","الثلاثاء","الأربعاء","الخميس"];

    public ScheduleController(AppDbContext db) => _db = db;

    // ── GET /api/schedule?deptId=1&studyYear=الثانية ──────────
    [HttpGet]
    public async Task<IActionResult> GetGrid(
        [FromQuery] int?    deptId,
        [FromQuery] string? studyYear,
        [FromQuery] string? semester)
    {
        var query = _db.Schedules
            .Include(s => s.Subject)
            .Include(s => s.Teacher)
            .Include(s => s.Department)
            .AsQueryable();

        if (deptId.HasValue)    query = query.Where(s => s.DeptId    == deptId);
        if (!string.IsNullOrEmpty(studyYear)) query = query.Where(s => s.StudyYear == studyYear);
        if (!string.IsNullOrEmpty(semester))  query = query.Where(s => s.Semester  == semester);

        var slots = await query.Select(s => new {
            s.Id, s.DayOfWeek, s.StartTime, s.EndTime,
            s.Room, s.LectureType, s.Semester, s.StudyYear,
            SubjectName  = s.Subject!.Name,
            SubjectCode  = s.Subject.Code,
            TeacherName  = s.Teacher!.Name,
            TeacherTitle = s.Teacher.Title,
            DeptName     = s.Department!.Name,
        }).ToListAsync();

        // تحويل لـ grid [day -> [slots]]
        var grid = Days.ToDictionary(
            d => d,
            d => slots.Where(s => s.DayOfWeek == d)
                      .OrderBy(s => s.StartTime)
                      .ToList()
        );

        return Ok(grid);
    }

    // ── GET /api/schedule/{id} ────────────────────────────────
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var slot = await _db.Schedules
            .Include(s => s.Subject)
            .Include(s => s.Teacher)
            .Include(s => s.Department)
            .Where(s => s.Id == id)
            .Select(s => new {
                s.Id, s.SubjectId, s.TeacherId, s.DeptId,
                s.StudyYear, s.DayOfWeek, s.StartTime, s.EndTime,
                s.Room, s.LectureType, s.Semester,
                SubjectName  = s.Subject!.Name,
                TeacherName  = s.Teacher!.Name,
                DeptName     = s.Department!.Name,
            })
            .FirstOrDefaultAsync();

        return slot is null ? NotFound(new { message = "المحاضرة غير موجودة" }) : Ok(slot);
    }

    // ── POST /api/schedule ────────────────────────────────────
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ScheduleRequest req)
    {
        // تحقق من التعارض
        var conflict = await _db.Schedules.AnyAsync(s =>
            s.DayOfWeek == req.DayOfWeek &&
            s.Semester  == req.Semester  &&
            s.StartTime < req.EndTime    &&
            s.EndTime   > req.StartTime  &&
            (s.TeacherId == req.TeacherId || s.Room == req.Room));

        if (conflict)
            return Conflict(new { message = "يوجد تعارض في الجدول — نفس القاعة أو الأستاذ في هذا الوقت" });

        var slot = new Schedule {
            SubjectId   = req.SubjectId,
            TeacherId   = req.TeacherId,
            DeptId      = req.DeptId,
            StudyYear   = req.StudyYear,
            DayOfWeek   = req.DayOfWeek,
            StartTime   = req.StartTime,
            EndTime     = req.EndTime,
            Room        = req.Room,
            LectureType = req.LectureType ?? "نظري",
            Semester    = req.Semester    ?? "الفصل الأول 2025-2026",
        };

        _db.Schedules.Add(slot);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = slot.Id },
            new { slot.Id, message = "تمت إضافة المحاضرة بنجاح" });
    }

    // ── PUT /api/schedule/{id} ────────────────────────────────
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ScheduleRequest req)
    {
        var slot = await _db.Schedules.FindAsync(id);
        if (slot is null) return NotFound(new { message = "المحاضرة غير موجودة" });

        var conflict = await _db.Schedules.AnyAsync(s =>
            s.Id        != id            &&
            s.DayOfWeek == req.DayOfWeek &&
            s.Semester  == req.Semester  &&
            s.StartTime < req.EndTime    &&
            s.EndTime   > req.StartTime  &&
            (s.TeacherId == req.TeacherId || s.Room == req.Room));

        if (conflict)
            return Conflict(new { message = "يوجد تعارض في الجدول" });

        slot.SubjectId   = req.SubjectId;
        slot.TeacherId   = req.TeacherId;
        slot.DeptId      = req.DeptId;
        slot.StudyYear   = req.StudyYear;
        slot.DayOfWeek   = req.DayOfWeek;
        slot.StartTime   = req.StartTime;
        slot.EndTime     = req.EndTime;
        slot.Room        = req.Room;
        slot.LectureType = req.LectureType ?? "نظري";
        slot.Semester    = req.Semester    ?? "الفصل الأول 2025-2026";

        await _db.SaveChangesAsync();
        return Ok(new { message = "تم التحديث بنجاح" });
    }

    // ── DELETE /api/schedule/{id} ─────────────────────────────
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var slot = await _db.Schedules.FindAsync(id);
        if (slot is null) return NotFound(new { message = "المحاضرة غير موجودة" });

        _db.Schedules.Remove(slot);
        await _db.SaveChangesAsync();
        return Ok(new { message = "تم حذف المحاضرة بنجاح" });
    }
}

public record ScheduleRequest(
    int      SubjectId,
    int      TeacherId,
    int      DeptId,
    string   StudyYear,
    string   DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string?  Room,
    string?  LectureType,
    string?  Semester
);
