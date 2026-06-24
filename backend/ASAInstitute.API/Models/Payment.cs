namespace ASAInstitute.API.Models;

public class Payment
{
    public int Id { get; set; }
    public string ReceiptNo { get; set; } = string.Empty;
    public int StudentId { get; set; }
    public string FeeType { get; set; } = string.Empty;
    public decimal AmountDue { get; set; }
    public decimal AmountPaid { get; set; }
    public string PaymentMethod { get; set; } = "كاش";
    public DateOnly? PaymentDate { get; set; }
    public string Status { get; set; } = "متأخر";
    public string? Notes { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Student? Student { get; set; }
}
