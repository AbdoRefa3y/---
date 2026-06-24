using ASAInstitute.API.Data;
using ASAInstitute.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASAInstitute.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public PaymentsController(AppDbContext db) => _db = db;

    // ── GET /api/payments ─────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int?    studentId,
        [FromQuery] string? feeType,
        [FromQuery] string? status,
        [FromQuery] string? month,
        [FromQuery] string? search)
    {
        var query = _db.Payments
            .Include(p => p.Student)
            .AsQueryable();

        if (studentId.HasValue)
            query = query.Where(p => p.StudentId == studentId);
        if (!string.IsNullOrEmpty(feeType))
            query = query.Where(p => p.FeeType == feeType);
        if (!string.IsNullOrEmpty(status))
            query = query.Where(p => p.Status == status);
        if (!string.IsNullOrEmpty(month))
        {
            var parts = month.Split('-');
            var mYear  = int.Parse(parts[0]);
            var mMonth = int.Parse(parts[1]);
            query = query.Where(p => p.PaymentDate.HasValue &&
                p.PaymentDate.Value.Year  == mYear &&
                p.PaymentDate.Value.Month == mMonth);
        }
        if (!string.IsNullOrEmpty(search))
            query = query.Where(p =>
                (p.Student!.FirstName + " " + p.Student.LastName).Contains(search) ||
                p.Student.StudentNo.Contains(search) ||
                p.ReceiptNo.Contains(search));

        var data = await query
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new {
                p.Id, p.ReceiptNo,
                StudentName = p.Student!.FirstName + " " + p.Student.LastName,
                p.Student.StudentNo,
                p.FeeType, p.AmountDue, p.AmountPaid,
                Remaining   = p.AmountDue - p.AmountPaid,
                p.PaymentMethod, p.PaymentDate, p.Status, p.Notes
            })
            .ToListAsync();

        return Ok(data);
    }

    // ── GET /api/payments/stats ───────────────────────────────
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats([FromQuery] string? month)
    {
        var query = _db.Payments.AsQueryable();

        if (!string.IsNullOrEmpty(month))
        {
            var y = int.Parse(month.Split('-')[0]);
            var m = int.Parse(month.Split('-')[1]);
            query = query.Where(p => p.PaymentDate.HasValue &&
                p.PaymentDate.Value.Year == y && p.PaymentDate.Value.Month == m);
        }

        var stats = await query.GroupBy(_ => 1).Select(g => new {
            Collected    = g.Sum(p => p.AmountPaid),
            Billed       = g.Sum(p => p.AmountDue),
            Outstanding  = g.Sum(p => p.AmountDue - p.AmountPaid),
            Transactions = g.Count(),
            FullyPaid    = g.Count(p => p.Status == "مدفوع"),
            Partial      = g.Count(p => p.Status == "جزئي"),
            Overdue      = g.Count(p => p.Status == "متأخر"),
        }).FirstOrDefaultAsync();

        return Ok(stats);
    }

    // ── GET /api/payments/{id} ────────────────────────────────
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var payment = await _db.Payments
            .Include(p => p.Student)
            .Where(p => p.Id == id)
            .Select(p => new {
                p.Id, p.ReceiptNo,
                StudentName = p.Student!.FirstName + " " + p.Student.LastName,
                p.Student.StudentNo,
                p.FeeType, p.AmountDue, p.AmountPaid,
                Remaining   = p.AmountDue - p.AmountPaid,
                p.PaymentMethod, p.PaymentDate, p.Status, p.Notes, p.CreatedAt
            })
            .FirstOrDefaultAsync();

        return payment is null ? NotFound(new { message = "الدفعة غير موجودة" }) : Ok(payment);
    }

    // ── POST /api/payments ────────────────────────────────────
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PaymentRequest req)
    {
        if (!await _db.Students.AnyAsync(s => s.Id == req.StudentId))
            return NotFound(new { message = "الطالب غير موجود" });

        var amountPaid = req.AmountPaid ?? 0;
        var status     = amountPaid >= req.AmountDue ? "مدفوع"
                       : amountPaid > 0              ? "جزئي"
                       :                               "متأخر";

        var payment = new Payment {
            ReceiptNo     = await GenerateReceiptNo(),
            StudentId     = req.StudentId,
            FeeType       = req.FeeType,
            AmountDue     = req.AmountDue,
            AmountPaid    = amountPaid,
            PaymentMethod = req.PaymentMethod ?? "كاش",
            PaymentDate   = amountPaid > 0 ? (req.PaymentDate ?? DateOnly.FromDateTime(DateTime.Today)) : null,
            Status        = status,
            Notes         = req.Notes,
        };

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = payment.Id },
            new { payment.Id, payment.ReceiptNo, message = "تم تسجيل الدفعة بنجاح" });
    }

    // ── PATCH /api/payments/{id}/pay ─────────────────────────
    [HttpPatch("{id:int}/pay")]
    public async Task<IActionResult> AddPayment(int id, [FromBody] AddPaymentRequest req)
    {
        var payment = await _db.Payments.FindAsync(id);
        if (payment is null) return NotFound(new { message = "الدفعة غير موجودة" });

        payment.AmountPaid    = Math.Min(payment.AmountPaid + req.Amount, payment.AmountDue);
        payment.PaymentMethod = req.Method ?? payment.PaymentMethod;
        payment.PaymentDate   = DateOnly.FromDateTime(DateTime.Today);
        payment.Status        = payment.AmountPaid >= payment.AmountDue ? "مدفوع" : "جزئي";

        await _db.SaveChangesAsync();
        return Ok(new { message = "تم تسجيل الدفعة", payment.Status, payment.AmountPaid });
    }

    // ── DELETE /api/payments/{id} ─────────────────────────────
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var payment = await _db.Payments.FindAsync(id);
        if (payment is null) return NotFound(new { message = "الدفعة غير موجودة" });

        _db.Payments.Remove(payment);
        await _db.SaveChangesAsync();
        return Ok(new { message = "تم الحذف بنجاح" });
    }

    // ── Helper ────────────────────────────────────────────────
    private async Task<string> GenerateReceiptNo()
    {
        var prefix  = $"PAY-{DateTime.Today.Year}-";
        var lastNo  = await _db.Payments
            .Where(p => p.ReceiptNo.StartsWith(prefix))
            .OrderByDescending(p => p.ReceiptNo)
            .Select(p => p.ReceiptNo)
            .FirstOrDefaultAsync();

        var seq = lastNo is null ? 1
                : int.Parse(lastNo.Replace(prefix, "")) + 1;

        return prefix + seq.ToString("D4");
    }
}

public record PaymentRequest(
    int      StudentId,
    string   FeeType,
    decimal  AmountDue,
    decimal? AmountPaid,
    string?  PaymentMethod,
    DateOnly? PaymentDate,
    string?  Notes
);

public record AddPaymentRequest(decimal Amount, string? Method);
