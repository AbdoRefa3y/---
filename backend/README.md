# ASA Institute — Backend Setup

## المتطلبات
- .NET 8 SDK → https://dotnet.microsoft.com/download
- MySQL (XAMPP أو MySQL Workbench)

## خطوات التشغيل

### 1. إنشاء قاعدة البيانات
```sql
-- شغّل ملف database/schema.sql في MySQL Workbench أو phpMyAdmin
```

### 2. تثبيت الـ Packages
```bash
cd backend/ASAInstitute.API
dotnet restore
```

### 3. تشغيل الـ API
```bash
dotnet run
```
الـ API هيشتغل على: `http://localhost:5000`
Swagger UI على: `http://localhost:5000/swagger`

## API Endpoints

| Method | Endpoint | الوظيفة |
|--------|----------|---------|
| GET    | /api/students | كل الطلاب |
| POST   | /api/students | إضافة طالب |
| PUT    | /api/students/{id} | تعديل طالب |
| DELETE | /api/students/{id} | حذف طالب |
| GET    | /api/attendance/sheet | كشف الحضور |
| POST   | /api/attendance/mark | تسجيل الحضور |
| GET    | /api/attendance/report | تقرير الحضور |
| GET    | /api/schedule | الجدول الدراسي |
| POST   | /api/schedule | إضافة محاضرة |
| GET    | /api/payments | المدفوعات |
| POST   | /api/payments | تسجيل دفعة |
| GET    | /api/grades | الدرجات |
| POST   | /api/grades/bulk | حفظ درجات دفعة واحدة |

## ربط الـ Frontend
أضف في أي صفحة HTML:
```html
<script src="../api.js"></script>
```
ثم استخدم:
```js
const students = await API.students.getAll({ search: 'أحمد' });
```
