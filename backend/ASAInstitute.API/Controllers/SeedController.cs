using ASAInstitute.API.Data;
using ASAInstitute.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASAInstitute.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeedController : ControllerBase
{
    private readonly AppDbContext _db;
    public SeedController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Seed()
    {
        if (await _db.Students.AnyAsync())
            return Ok(new { message = "البيانات موجودة ✅", seeded = false });

        // أقسام
        var depts = new List<Department> {
            new() { Name="نظم معلومات", Code="IS"  },
            new() { Name="محاسبة",       Code="ACC" },
            new() { Name="إدارة أعمال",  Code="BUS" },
        };
        _db.Departments.AddRange(depts);
        await _db.SaveChangesAsync();

        // معلمين
        var teachers = new List<Teacher> {
            new() { Name="د. محمد السيد",  Title="د.", Email="msayed@asa.edu",  Phone="01012345601", DeptId=depts[0].Id },
            new() { Name="د. فاطمة حسن",   Title="د.", Email="fhasan@asa.edu",  Phone="01012345602", DeptId=depts[1].Id },
            new() { Name="د. أحمد خالد",   Title="د.", Email="akhalid@asa.edu", Phone="01012345603", DeptId=depts[2].Id },
            new() { Name="أ. نور إبراهيم", Title="أ.", Email="nour@asa.edu",    Phone="01012345604", DeptId=depts[0].Id },
        };
        _db.Teachers.AddRange(teachers);
        await _db.SaveChangesAsync();

        // مواد
        var subjects = new List<Subject> {
            new() { Name="قواعد البيانات",      Code="IS101",  DeptId=depts[0].Id, StudyYear="الثانية", Credits=3 },
            new() { Name="برمجة تطبيقات الويب", Code="IS102",  DeptId=depts[0].Id, StudyYear="الثانية", Credits=3 },
            new() { Name="مبادئ المحاسبة",      Code="ACC101", DeptId=depts[1].Id, StudyYear="الأولى",  Credits=3 },
            new() { Name="مبادئ الإدارة",        Code="BUS101", DeptId=depts[2].Id, StudyYear="الأولى",  Credits=3 },
        };
        _db.Subjects.AddRange(subjects);
        await _db.SaveChangesAsync();

        // طلاب
        var D = DateOnly.FromDateTime;
        var students = new List<Student> {
            new() { FirstName="أحمد",  LastName="محمد علي",      NationalId="29901010100001", BirthDate=D(new DateTime(1999,1,1)),  Gender="ذكر",  Phone="01012345678", Email="ahmed@asa.edu",   DeptId=depts[0].Id, StudyYear="الثانية", StudyType="منتظم",  Status="مسجّل", Gov="القاهرة",    City="التجمع",       RegDate=D(new DateTime(2024,9,1)) },
            new() { FirstName="سارة",  LastName="حسن إبراهيم",   NationalId="20002020200002", BirthDate=D(new DateTime(2000,2,2)),  Gender="أنثى", Phone="01098765432", Email="sara@asa.edu",    DeptId=depts[1].Id, StudyYear="الأولى",  StudyType="منتظم",  Status="مسجّل", Gov="القاهرة",    City="مدينة نصر",    RegDate=D(new DateTime(2025,9,1)) },
            new() { FirstName="محمود", LastName="خالد أحمد",     NationalId="20003030300003", BirthDate=D(new DateTime(2000,3,3)),  Gender="ذكر",  Phone="01123456789", Email="mahmoud@asa.edu", DeptId=depts[2].Id, StudyYear="الثالثة", StudyType="منتظم",  Status="معلّق", Gov="الجيزة",     City="المهندسين",    RegDate=D(new DateTime(2023,9,1)) },
            new() { FirstName="فاطمة", LastName="عمر سالم",      NationalId="20004040400004", BirthDate=D(new DateTime(2000,4,4)),  Gender="أنثى", Phone="01234567890", Email="fatma@asa.edu",   DeptId=depts[0].Id, StudyYear="الأولى",  StudyType="منتظم",  Status="مسجّل", Gov="الإسكندرية", City="سيدي بشر",     RegDate=D(new DateTime(2025,9,1)) },
            new() { FirstName="يوسف",  LastName="عبدالله مصطفى", NationalId="20005050500005", BirthDate=D(new DateTime(2000,5,5)),  Gender="ذكر",  Phone="01345678901", Email="youssef@asa.edu", DeptId=depts[1].Id, StudyYear="الثانية", StudyType="انتساب", Status="موقوف",Gov="القاهرة",    City="شبرا",         RegDate=D(new DateTime(2024,9,1)) },
            new() { FirstName="منى",   LastName="أحمد الشافعي",  NationalId="20006060600006", BirthDate=D(new DateTime(2000,6,6)),  Gender="أنثى", Phone="01456789012", Email="mona@asa.edu",    DeptId=depts[2].Id, StudyYear="الأولى",  StudyType="منتظم",  Status="مسجّل", Gov="الجيزة",     City="الدقي",        RegDate=D(new DateTime(2025,9,1)) },
            new() { FirstName="عمر",   LastName="سعيد إبراهيم",  NationalId="19970707070007", BirthDate=D(new DateTime(1997,7,7)),  Gender="ذكر",  Phone="01567890123", Email="omar@asa.edu",    DeptId=depts[0].Id, StudyYear="الثالثة", StudyType="منتظم",  Status="مسجّل", Gov="القاهرة",    City="عين شمس",      RegDate=D(new DateTime(2023,9,1)) },
            new() { FirstName="نور",   LastName="محمد خليل",     NationalId="20018080800008", BirthDate=D(new DateTime(2001,8,8)),  Gender="أنثى", Phone="01678901234", Email="nour2@asa.edu",   DeptId=depts[1].Id, StudyYear="الثانية", StudyType="منتظم",  Status="مسجّل", Gov="القاهرة",    City="حلوان",        RegDate=D(new DateTime(2024,9,1)) },
            new() { FirstName="كريم",  LastName="علي حسين",      NationalId="20019090900009", BirthDate=D(new DateTime(2001,9,9)),  Gender="ذكر",  Phone="01789012345", Email="karim@asa.edu",   DeptId=depts[2].Id, StudyYear="الأولى",  StudyType="انتساب", Status="معلّق", Gov="القليوبية",  City="شبين",         RegDate=D(new DateTime(2025,9,1)) },
            new() { FirstName="هبة",   LastName="عبد الرحمن",    NationalId="20001010100010", BirthDate=D(new DateTime(2000,10,10)),Gender="أنثى", Phone="01890123456", Email="heba@asa.edu",    DeptId=depts[0].Id, StudyYear="الثانية", StudyType="منتظم",  Status="مسجّل", Gov="القاهرة",    City="مصر الجديدة",  RegDate=D(new DateTime(2024,9,1)) },
        };
        _db.Students.AddRange(students);
        await _db.SaveChangesAsync();

        // جدول
        _db.Schedules.AddRange(new List<Schedule> {
            new() { SubjectId=subjects[0].Id, TeacherId=teachers[0].Id, DeptId=depts[0].Id, StudyYear="الثانية", DayOfWeek="السبت",    StartTime=new TimeOnly(9,0),  EndTime=new TimeOnly(11,0), Room="A101", Semester="الأول" },
            new() { SubjectId=subjects[1].Id, TeacherId=teachers[3].Id, DeptId=depts[0].Id, StudyYear="الثانية", DayOfWeek="الأحد",    StartTime=new TimeOnly(11,0), EndTime=new TimeOnly(13,0), Room="B202", Semester="الأول" },
            new() { SubjectId=subjects[2].Id, TeacherId=teachers[1].Id, DeptId=depts[1].Id, StudyYear="الأولى",  DayOfWeek="الثلاثاء", StartTime=new TimeOnly(13,0), EndTime=new TimeOnly(15,0), Room="C303", Semester="الأول" },
            new() { SubjectId=subjects[3].Id, TeacherId=teachers[2].Id, DeptId=depts[2].Id, StudyYear="الأولى",  DayOfWeek="السبت",    StartTime=new TimeOnly(11,0), EndTime=new TimeOnly(13,0), Room="D404", Semester="الأول" },
        });
        await _db.SaveChangesAsync();

        // مدفوعات
        _db.Payments.AddRange(new List<Payment> {
            new() { StudentId=students[0].Id, FeeType="رسوم دراسية", AmountDue=2500, AmountPaid=2500, PaymentDate=D(new DateTime(2026,8,25)), Status="مدفوع"     },
            new() { StudentId=students[0].Id, FeeType="رسوم تسجيل",  AmountDue=500,  AmountPaid=500,  PaymentDate=D(new DateTime(2026,8,25)), Status="مدفوع"     },
            new() { StudentId=students[1].Id, FeeType="رسوم دراسية", AmountDue=2500, AmountPaid=2500, PaymentDate=D(new DateTime(2026,9,5)),  Status="مدفوع"     },
            new() { StudentId=students[2].Id, FeeType="رسوم دراسية", AmountDue=2500, AmountPaid=0,    PaymentDate=null,                       Status="غير مدفوع" },
            new() { StudentId=students[3].Id, FeeType="رسوم دراسية", AmountDue=2500, AmountPaid=2500, PaymentDate=D(new DateTime(2026,9,1)),  Status="مدفوع"     },
            new() { StudentId=students[4].Id, FeeType="رسوم دراسية", AmountDue=2500, AmountPaid=0,    PaymentDate=null,                       Status="متأخر"     },
            new() { StudentId=students[5].Id, FeeType="رسوم دراسية", AmountDue=2500, AmountPaid=2500, PaymentDate=D(new DateTime(2026,8,30)), Status="مدفوع"     },
            new() { StudentId=students[6].Id, FeeType="رسوم دراسية", AmountDue=2500, AmountPaid=0,    PaymentDate=null,                       Status="غير مدفوع" },
            new() { StudentId=students[7].Id, FeeType="رسوم دراسية", AmountDue=2500, AmountPaid=2500, PaymentDate=D(new DateTime(2026,9,10)), Status="مدفوع"     },
            new() { StudentId=students[8].Id, FeeType="رسوم دراسية", AmountDue=2500, AmountPaid=0,    PaymentDate=null,                       Status="متأخر"     },
            new() { StudentId=students[9].Id, FeeType="رسوم دراسية", AmountDue=2500, AmountPaid=2500, PaymentDate=D(new DateTime(2026,8,20)), Status="مدفوع"     },
        });
        await _db.SaveChangesAsync();

        // درجات
        _db.Grades.AddRange(new List<Grade> {
            new() { StudentId=students[0].Id, SubjectId=subjects[0].Id, Semester="الأول", Midterm=28, FinalExam=45 },
            new() { StudentId=students[1].Id, SubjectId=subjects[0].Id, Semester="الأول", Midterm=25, FinalExam=40 },
            new() { StudentId=students[2].Id, SubjectId=subjects[0].Id, Semester="الأول", Midterm=20, FinalExam=35 },
            new() { StudentId=students[3].Id, SubjectId=subjects[0].Id, Semester="الأول", Midterm=30, FinalExam=48 },
            new() { StudentId=students[4].Id, SubjectId=subjects[0].Id, Semester="الأول", Midterm=15, FinalExam=28 },
            new() { StudentId=students[0].Id, SubjectId=subjects[1].Id, Semester="الأول", Midterm=27, FinalExam=43 },
            new() { StudentId=students[1].Id, SubjectId=subjects[2].Id, Semester="الأول", Midterm=26, FinalExam=42 },
            new() { StudentId=students[5].Id, SubjectId=subjects[3].Id, Semester="الأول", Midterm=29, FinalExam=46 },
        });
        await _db.SaveChangesAsync();

        return Ok(new { message="✅ تم إضافة البيانات بنجاح!", seeded=true, students=students.Count });
    }
}
