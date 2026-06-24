using ASAInstitute.API.Data;
using ASAInstitute.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASAInstitute.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public StudentsController(AppDbContext db) => _db = db;

    // ── GET /api/students ─────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] int?    deptId,
        [FromQuery] string? studyYear,
        [FromQuery] string? status,
        [FromQuery] int page  = 1,
        [FromQuery] int limit = 15)
    {
        var query = _db.Students
            .Include(s => s.Department)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(s =>
                (s.FirstName + " " + s.LastName).Contains(search) ||
                s.StudentNo.Contains(search) ||
                s.NationalId.Contains(search));

        if (deptId.HasValue)
            query = query.Where(s => s.DeptId == deptId);

        if (!string.IsNullOrEmpty(studyYear))
            query = query.Where(s => s.StudyYear == studyYear);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(s => s.Status == status);

        var total = await query.CountAsync();
        var data  = await query
            .OrderByDescending(s => s.Id)
            .Skip((page - 1) * limit)
            .Take(limit)
            .Select(s => new {
                s.Id, s.StudentNo, s.FirstName, s.LastName,
                FullName       = s.FirstName + " " + s.LastName,
                s.NationalId,  s.Gender, s.Phone, s.Email,
                s.DeptId,      DepartmentName = s.Department!.Name,
                s.StudyYear,   s.StudyType,   s.Status,
                s.Gov,         s.City,        s.RegDate
            })
            .ToListAsync();

        return Ok(new {
            data,
            total,
            page,
            limit,
            totalPages = (int)Math.Ceiling(total / (double)limit)
        });
    }

    // ── GET /api/students/stats ───────────────────────────────
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _db.Students.GroupBy(_ => 1).Select(g => new {
            Total     = g.Count(),
            Active    = g.Count(s => s.Status == "نشط"),
            Suspended = g.Count(s => s.Status == "موقوف"),
            Graduated = g.Count(s => s.Status == "متخرج"),
            Male      = g.Count(s => s.Gender  == "ذكر"),
            Female    = g.Count(s => s.Gender  == "أنثى"),
        }).FirstOrDefaultAsync();

        return Ok(stats ?? new { Total=0, Active=0, Suspended=0, Graduated=0, Male=0, Female=0 });
    }

    // ── GET /api/students/{id} ────────────────────────────────
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _db.Students
            .Include(s => s.Department)
            .Where(s => s.Id == id)
            .Select(s => new {
                s.Id, s.StudentNo, s.FirstName, s.LastName,
                FullName       = s.FirstName + " " + s.LastName,
                s.NationalId,  s.BirthDate, s.Gender,
                s.Phone,       s.Email,
                s.DeptId,      DepartmentName = s.Department!.Name,
                s.StudyYear,   s.StudyType,   s.Status,
                s.Gov,         s.City,        s.Address,   s.RegDate
            })
            .FirstOrDefaultAsync();

        return student is null ? NotFound(new { message = "الطالب غير موجود" }) : Ok(student);
    }

    // ── POST /api/students ────────────────────────────────────
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StudentRequest req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        // تحقق من عدم تكرار الهوية الوطنية
        if (await _db.Students.AnyAsync(s => s.NationalId == req.NationalId))
            return Conflict(new { message = "رقم الهوية الوطنية مسجل مسبقاً" });

        var student = new Student {
            FirstName  = req.FirstName,
            LastName   = req.LastName,
            NationalId = req.NationalId,
            BirthDate  = req.BirthDate,
            Gender     = req.Gender,
            Phone      = req.Phone,
            Email      = req.Email,
            DeptId     = req.DeptId,
            StudyYear  = req.StudyYear,
            StudyType  = req.StudyType ?? "منتظم",
            Gov        = req.Gov,
            City       = req.City,
            Address    = req.Address,
            RegDate    = req.RegDate ?? DateOnly.FromDateTime(DateTime.Today),
        };

        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = student.Id },
            new { student.Id, student.StudentNo, message = "تم تسجيل الطالب بنجاح" });
    }

    // ── PUT /api/students/{id} ────────────────────────────────
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] StudentRequest req)
    {
        var student = await _db.Students.FindAsync(id);
        if (student is null) return NotFound(new { message = "الطالب غير موجود" });

        // تحقق من تكرار الهوية (باستثناء نفس الطالب)
        if (await _db.Students.AnyAsync(s => s.NationalId == req.NationalId && s.Id != id))
            return Conflict(new { message = "رقم الهوية الوطنية مسجل لطالب آخر" });

        student.FirstName  = req.FirstName;
        student.LastName   = req.LastName;
        student.NationalId = req.NationalId;
        student.BirthDate  = req.BirthDate;
        student.Gender     = req.Gender;
        student.Phone      = req.Phone;
        student.Email      = req.Email;
        student.DeptId     = req.DeptId;
        student.StudyYear  = req.StudyYear;
        student.StudyType  = req.StudyType ?? "منتظم";
        student.Status     = req.Status    ?? "نشط";
        student.Gov        = req.Gov;
        student.City       = req.City;
        student.Address    = req.Address;

        await _db.SaveChangesAsync();
        return Ok(new { message = "تم تحديث البيانات بنجاح" });
    }

    // ── DELETE /api/students/{id} ─────────────────────────────
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student is null) return NotFound(new { message = "الطالب غير موجود" });

        _db.Students.Remove(student);
        await _db.SaveChangesAsync();
        return Ok(new { message = "تم حذف الطالب بنجاح" });
    }
}

// ── Request DTO ───────────────────────────────────────────────
public record StudentRequest(
    string      FirstName,
    string      LastName,
    string      NationalId,
    DateOnly?   BirthDate,
    string      Gender,
    string?     Phone,
    string?     Email,
    int         DeptId,
    string      StudyYear,
    string?     StudyType,
    string?     Status,
    string?     Gov,
    string?     City,
    string?     Address,
    DateOnly?   RegDate
);
