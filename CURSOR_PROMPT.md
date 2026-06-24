# برومبت Cursor — مشروع معهد ASA
## انسخ كل ده والصقه في Cursor في أول كل جلسة

---

أنت مساعد برمجي متخصص في هذا المشروع. اقرأ كل السياق التالي قبل أي رد.

## المشروع
نظام إدارة معهد تعليمي (ASA Institute) — مشروع تخرج يُباع كـ SaaS.
**المعمارية:** HTML Frontend → ASP.NET Core Web API (.NET 8) → MySQL

## التشغيل
- API: `dotnet run --project "C:\Users\Abdullah\Desktop\ASA المعهد\معهد ASA\backend\ASAInstitute.API\ASAInstitute.API.csproj"` → localhost:5000
- Frontend: `python -m http.server 3000` في مجلد frontend → localhost:3000
- DB: XAMPP MySQL → قاعدة `asa_institute`
- Swagger: http://localhost:5000/swagger

---

## هيكل الملفات الكامل

```
معهد ASA/
├── frontend/
│   ├── api.js                 ← عميل API مشترك
│   ├── index.html             ← Dashboard
│   ├── 01-students/list.html  ✅ مربوط بـ API
│   ├── 01-students/add.html   ✅ مربوط بـ API
│   ├── 01-students/edit.html  ✅ مربوط بـ API
│   ├── 02-attendance/mark.html
│   ├── 02-attendance/report.html
│   ├── 03-schedule/view.html
│   ├── 03-schedule/add.html
│   ├── 04-payments/list.html
│   ├── 04-payments/add.html
│   ├── 05-grades/enter.html
│   └── 05-grades/view.html
│
└── backend/ASAInstitute.API/
    ├── Program.cs
    ├── appsettings.json
    ├── Data/AppDbContext.cs
    ├── Models/ (Student, Department, Payment, Grade, Attendance, Schedule, Teacher, Subject)
    └── Controllers/
        ├── StudentsController.cs
        ├── AttendanceController.cs
        ├── ScheduleController.cs
        ├── PaymentsController.cs
        ├── GradesController.cs
        └── DepartmentsController.cs
```

---

## api.js (الملف الكامل)

```js
const API = {
  BASE_URL: 'http://localhost:5000/api',

  async request(method, endpoint, body = null) {
    const opts = { method, headers: { 'Content-Type': 'application/json' } };
    if (body) opts.body = JSON.stringify(body);
    const res = await fetch(this.BASE_URL + endpoint, opts);
    const data = await res.json().catch(() => ({}));
    if (!res.ok) throw { status: res.status, ...data };
    return data;
  },

  get:    (url)       => API.request('GET',    url),
  post:   (url, body) => API.request('POST',   url, body),
  put:    (url, body) => API.request('PUT',    url, body),
  patch:  (url, body) => API.request('PATCH',  url, body),
  delete: (url)       => API.request('DELETE', url),

  students: {
    getAll:   (p={}) => API.get('/students?'   + new URLSearchParams(p)),
    getById:  (id)   => API.get(`/students/${id}`),
    getStats: ()     => API.get('/students/stats'),
    create:   (d)    => API.post('/students', d),
    update:   (id,d) => API.put(`/students/${id}`, d),
    delete:   (id)   => API.delete(`/students/${id}`),
  },
  attendance: {
    getSheet:  (subjectId, date) => API.get(`/attendance/sheet?subjectId=${subjectId}&date=${date}`),
    mark:      (d)               => API.post('/attendance/mark', d),
    getReport: (p={})            => API.get('/attendance/report?' + new URLSearchParams(p)),
    getAtRisk: (t=75)            => API.get(`/attendance/at-risk?threshold=${t}`),
  },
  schedule: {
    getGrid: (p={}) => API.get('/schedule?' + new URLSearchParams(p)),
    getById: (id)   => API.get(`/schedule/${id}`),
    create:  (d)    => API.post('/schedule', d),
    update:  (id,d) => API.put(`/schedule/${id}`, d),
    delete:  (id)   => API.delete(`/schedule/${id}`),
  },
  payments: {
    getAll:   (p={})   => API.get('/payments?' + new URLSearchParams(p)),
    getById:  (id)     => API.get(`/payments/${id}`),
    getStats: (month)  => API.get(`/payments/stats?month=${month||''}`),
    create:   (d)      => API.post('/payments', d),
    pay:      (id,d)   => API.patch(`/payments/${id}/pay`, d),
    delete:   (id)     => API.delete(`/payments/${id}`),
  },
  grades: {
    getAll:   (p={}) => API.get('/grades?' + new URLSearchParams(p)),
    getStats: (p={}) => API.get('/grades/stats?' + new URLSearchParams(p)),
    save:     (d)    => API.post('/grades', d),
    bulkSave: (l)    => API.post('/grades/bulk', l),
    delete:   (id)   => API.delete(`/grades/${id}`),
  },
  departments: {
    getAll:      ()      => API.get('/departments'),
    getSubjects: (p={})  => API.get('/departments/subjects?' + new URLSearchParams(p)),
    getTeachers: (dId)   => API.get(`/departments/teachers?deptId=${dId||''}`),
  },
};
```

---

## API Responses (المهم جداً)

```js
// GET /api/students → { data: [...], total: N, page: N, limit: N, totalPages: N }
// GET /api/students/{id} → { id, studentNo, firstName, lastName, nationalId,
//   gender, phone, email, deptId, departmentName, studyYear, studyType,
//   status, gov, city, regDate }
// GET /api/payments/stats → { total, paid, unpaid, overdue, totalAmount, paidAmount }
// GET /api/attendance/sheet → [{ studentId, studentName, status }]
// GET /api/schedule → { السبت:[...], الأحد:[...], ... }
```

---

## قاعدة البيانات — الجداول

```sql
departments  (id, name, code)
students     (id, student_no AUTO, first_name, last_name, national_id,
              birth_date, gender, phone, email, dept_id, study_year,
              study_type, status, gov, city, address, enrollment_date)
subjects     (id, name, code, dept_id, teacher_id, credit_hours, semester)
teachers     (id, name, email, phone, dept_id, specialization)
schedule     (id, subject_id, day_of_week, start_time, end_time, room, semester)
attendance   (id, student_id, subject_id, date, status, notes)
payments     (id, student_id, receipt_no AUTO, fee_type, amount,
              due_date, payment_date, status AUTO-trigger, notes)
grades       (id, student_id, subject_id, semester,
              midterm, final_exam, practical, attendance_grade, total COMPUTED)
```

---

## CSS Variables (لا تغيّرها)

```css
--blue-dark:#1a3a6b  --blue-mid:#2a5298  --red:#e63946
--red-hover:#c1121f  --bg:#f4f6f9
```
خط: Cairo | اتجاه: RTL | sidebar: يمين 220px ثابت

---

## القواعد التي يجب اتباعها دائماً

1. لا تضيف مكتبات JS خارجية — Vanilla JS فقط
2. لا تغير CSS Variables أو بنية الـ sidebar
3. لا تغير بنية Response الـ API — الـ Frontend يعتمد عليها
4. كل صفحة HTML تحتاج: `<script src="../api.js"></script>`
5. في C#: لا تضع logic داخل LINQ lambdas — احسب القيم قبلها
6. الـ DB فاضية — أي اختبار يحتاج إدخال بيانات أولاً من phpMyAdmin
7. اقرأ الملف قبل ما تعدّله — لا تكتب كود من الذاكرة

---

## المهمة الحالية

[**هنا تكتب أنت المهمة المحددة اللي عايزها**]

مثال:
- "في list.html، الجدول بيظهر 'جار التحميل' ولا بيكمل. اكتشف ليه واصلحه"
- "أضف صفحة تقارير شهرية تجيب بيانات من /api/payments/stats"
- "اعمل seed data في phpMyAdmin لـ 5 طلاب و 3 أقسام"
