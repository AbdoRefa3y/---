using ASAInstitute.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ASAInstitute.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Student>    Students    => Set<Student>();
    public DbSet<Subject>    Subjects    => Set<Subject>();
    public DbSet<Teacher>    Teachers    => Set<Teacher>();
    public DbSet<Schedule>   Schedules   => Set<Schedule>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<Payment>    Payments    => Set<Payment>();
    public DbSet<Grade>      Grades      => Set<Grade>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        // ── Department ───────────────────────────────────────
        model.Entity<Department>(e => {
            e.ToTable("departments");
            e.HasKey(d => d.Id);
            e.Property(d => d.Id).HasColumnName("id");
            e.Property(d => d.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            e.Property(d => d.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            e.Property(d => d.HeadName).HasColumnName("head_name");
            e.Property(d => d.CreatedAt).HasColumnName("created_at");
        });

        // ── Student ──────────────────────────────────────────
        model.Entity<Student>(e => {
            e.ToTable("students");
            e.HasKey(s => s.Id);
            e.Property(s => s.Id).HasColumnName("id");
            e.Property(s => s.StudentNo).HasColumnName("student_no").HasMaxLength(10).IsRequired();
            e.Property(s => s.FirstName).HasColumnName("first_name").HasMaxLength(60).IsRequired();
            e.Property(s => s.LastName).HasColumnName("last_name").HasMaxLength(60).IsRequired();
            e.Property(s => s.NationalId).HasColumnName("national_id").HasMaxLength(14).IsRequired();
            e.Property(s => s.BirthDate).HasColumnName("birth_date");
            e.Property(s => s.Gender).HasColumnName("gender").HasMaxLength(10).IsRequired();
            e.Property(s => s.Phone).HasColumnName("phone").HasMaxLength(15);
            e.Property(s => s.Email).HasColumnName("email").HasMaxLength(150);
            e.Property(s => s.DeptId).HasColumnName("dept_id");
            e.Property(s => s.StudyYear).HasColumnName("study_year").HasMaxLength(20).IsRequired();
            e.Property(s => s.StudyType).HasColumnName("study_type").HasMaxLength(20).HasDefaultValue("منتظم");
            e.Property(s => s.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("نشط");
            e.Property(s => s.Gov).HasColumnName("gov");
            e.Property(s => s.City).HasColumnName("city");
            e.Property(s => s.Address).HasColumnName("address");
            e.Property(s => s.RegDate).HasColumnName("reg_date");
            e.Property(s => s.CreatedAt).HasColumnName("created_at");
            e.Property(s => s.UpdatedAt).HasColumnName("updated_at");
            e.Ignore(s => s.FullName);  // computed property

            e.HasOne(s => s.Department)
             .WithMany(d => d.Students)
             .HasForeignKey(s => s.DeptId);
        });

        // ── Subject ──────────────────────────────────────────
        model.Entity<Subject>(e => {
            e.ToTable("subjects");
            e.HasKey(s => s.Id);
            e.Property(s => s.Id).HasColumnName("id");
            e.Property(s => s.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            e.Property(s => s.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            e.Property(s => s.DeptId).HasColumnName("dept_id");
            e.Property(s => s.StudyYear).HasColumnName("study_year");
            e.Property(s => s.Credits).HasColumnName("credits").HasDefaultValue(3);
            e.Property(s => s.CreatedAt).HasColumnName("created_at");

            e.HasOne(s => s.Department)
             .WithMany(d => d.Subjects)
             .HasForeignKey(s => s.DeptId);
        });

        // ── Teacher ──────────────────────────────────────────
        model.Entity<Teacher>(e => {
            e.ToTable("teachers");
            e.HasKey(t => t.Id);
            e.Property(t => t.Id).HasColumnName("id");
            e.Property(t => t.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            e.Property(t => t.Title).HasColumnName("title").HasMaxLength(50);
            e.Property(t => t.Email).HasColumnName("email");
            e.Property(t => t.Phone).HasColumnName("phone");
            e.Property(t => t.DeptId).HasColumnName("dept_id");
            e.Property(t => t.CreatedAt).HasColumnName("created_at");
        });

        // ── Schedule ─────────────────────────────────────────
        model.Entity<Schedule>(e => {
            e.ToTable("schedule");
            e.HasKey(s => s.Id);
            e.Property(s => s.Id).HasColumnName("id");
            e.Property(s => s.SubjectId).HasColumnName("subject_id");
            e.Property(s => s.TeacherId).HasColumnName("teacher_id");
            e.Property(s => s.DeptId).HasColumnName("dept_id");
            e.Property(s => s.StudyYear).HasColumnName("study_year");
            e.Property(s => s.DayOfWeek).HasColumnName("day_of_week").HasMaxLength(20);
            e.Property(s => s.StartTime).HasColumnName("start_time");
            e.Property(s => s.EndTime).HasColumnName("end_time");
            e.Property(s => s.Room).HasColumnName("room");
            e.Property(s => s.LectureType).HasColumnName("lecture_type").HasDefaultValue("نظري");
            e.Property(s => s.Semester).HasColumnName("semester");
            e.Property(s => s.CreatedAt).HasColumnName("created_at");

            e.HasOne(s => s.Subject).WithMany(sub => sub.Schedules).HasForeignKey(s => s.SubjectId);
            e.HasOne(s => s.Teacher).WithMany(t => t.Schedules).HasForeignKey(s => s.TeacherId);
            e.HasOne(s => s.Department).WithMany().HasForeignKey(s => s.DeptId);
        });

        // ── Attendance ───────────────────────────────────────
        model.Entity<Attendance>(e => {
            e.ToTable("attendance");
            e.HasKey(a => a.Id);
            e.Property(a => a.Id).HasColumnName("id");
            e.Property(a => a.StudentId).HasColumnName("student_id");
            e.Property(a => a.SubjectId).HasColumnName("subject_id");
            e.Property(a => a.Date).HasColumnName("date");
            e.Property(a => a.Status).HasColumnName("status").HasMaxLength(10).HasDefaultValue("حاضر");
            e.Property(a => a.NotedBy).HasColumnName("noted_by");
            e.Property(a => a.CreatedAt).HasColumnName("created_at");

            e.HasIndex(a => new { a.StudentId, a.SubjectId, a.Date }).IsUnique();

            e.HasOne(a => a.Student).WithMany(s => s.Attendances).HasForeignKey(a => a.StudentId);
            e.HasOne(a => a.Subject).WithMany(s => s.Attendances).HasForeignKey(a => a.SubjectId);
        });

        // ── Payment ──────────────────────────────────────────
        model.Entity<Payment>(e => {
            e.ToTable("payments");
            e.HasKey(p => p.Id);
            e.Property(p => p.Id).HasColumnName("id");
            e.Property(p => p.ReceiptNo).HasColumnName("receipt_no").HasMaxLength(20).IsRequired();
            e.Property(p => p.StudentId).HasColumnName("student_id");
            e.Property(p => p.FeeType).HasColumnName("fee_type").HasMaxLength(50);
            e.Property(p => p.AmountDue).HasColumnName("amount_due").HasColumnType("decimal(10,2)");
            e.Property(p => p.AmountPaid).HasColumnName("amount_paid").HasColumnType("decimal(10,2)");
            e.Property(p => p.PaymentMethod).HasColumnName("payment_method").HasMaxLength(30).HasDefaultValue("كاش");
            e.Property(p => p.PaymentDate).HasColumnName("payment_date");
            e.Property(p => p.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("متأخر");
            e.Property(p => p.Notes).HasColumnName("notes");
            e.Property(p => p.CreatedBy).HasColumnName("created_by");
            e.Property(p => p.CreatedAt).HasColumnName("created_at");
            e.Property(p => p.UpdatedAt).HasColumnName("updated_at");

            e.HasOne(p => p.Student).WithMany(s => s.Payments).HasForeignKey(p => p.StudentId);
        });

        // ── Grade ────────────────────────────────────────────
        model.Entity<Grade>(e => {
            e.ToTable("grades");
            e.HasKey(g => g.Id);
            e.Property(g => g.Id).HasColumnName("id");
            e.Property(g => g.StudentId).HasColumnName("student_id");
            e.Property(g => g.SubjectId).HasColumnName("subject_id");
            e.Property(g => g.Semester).HasColumnName("semester");
            e.Property(g => g.Midterm).HasColumnName("midterm").HasColumnType("decimal(5,2)");
            e.Property(g => g.FinalExam).HasColumnName("final_exam").HasColumnType("decimal(5,2)");
            e.Property(g => g.EnteredBy).HasColumnName("entered_by");
            e.Property(g => g.CreatedAt).HasColumnName("created_at");
            e.Property(g => g.UpdatedAt).HasColumnName("updated_at");
            e.Ignore(g => g.Total);         // computed in C#
            e.Ignore(g => g.GradeLetter);   // computed in C#

            e.HasIndex(g => new { g.StudentId, g.SubjectId, g.Semester }).IsUnique();

            e.HasOne(g => g.Student).WithMany(s => s.Grades).HasForeignKey(g => g.StudentId);
            e.HasOne(g => g.Subject).WithMany(s => s.Grades).HasForeignKey(g => g.SubjectId);
        });
    }
}
