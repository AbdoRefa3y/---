-- ============================================================
--  ASA Institute — بيانات تجريبية
--  افتح phpMyAdmin → اختار asa_institute → SQL → الصق واضغط Go
--  ملاحظة: departments/teachers/subjects متوفرين أصلاً من schema.sql
--  هنا بنكمّل عليهم بس (head_name + طلاب + جدول + حضور + مدفوعات + درجات)
-- ============================================================

USE `asa_institute`;

-- ── مستخدمين ──────────────────────────────────────────────────
INSERT IGNORE INTO `users` (`name`, `email`, `password`, `role`) VALUES
  ('محمد أحمد',    'admin@asa.edu',   '$2a$10$dummyhashforadmin',   'admin'),
  ('سارة محمود',   'staff@asa.edu',   '$2a$10$dummyhashforstaff',   'staff'),
  ('أحمد علي',     'teacher@asa.edu', '$2a$10$dummyhashforteacher', 'teacher');

-- ── رؤساء الأقسام (من المدرسين الموجودين فعلاً من schema.sql) ──
UPDATE `departments` SET `head_name` = 'د. سامي حسن'   WHERE `code` = 'IS';
UPDATE `departments` SET `head_name` = 'د. هالة منصور' WHERE `code` = 'ACC';
UPDATE `departments` SET `head_name` = 'د. خالد فارس'  WHERE `code` = 'BUS';

-- ── طلاب (INSERT منفصل لكل طالب — الـ trigger بيقرأ AUTO_INCREMENT
--    من information_schema وغير دقيق وسط multi-row INSERT واحد) ──
INSERT INTO `students` (`first_name`,`last_name`,`national_id`,`birth_date`,`gender`,`phone`,`email`,`dept_id`,`study_year`,`study_type`,`status`,`gov`,`city`,`reg_date`)
  VALUES ('أحمد',    'محمد علي',       '29901010100001','1999-01-01','ذكر',  '01012345678','ahmed@email.com',   1,'الثانية','منتظم','نشط',  'القاهرة',  'التجمع الخامس', '2024-09-01');
INSERT INTO `students` (`first_name`,`last_name`,`national_id`,`birth_date`,`gender`,`phone`,`email`,`dept_id`,`study_year`,`study_type`,`status`,`gov`,`city`,`reg_date`)
  VALUES ('سارة',    'حسن إبراهيم',   '20002020200002','2000-02-02','أنثى', '01098765432','sara@email.com',    2,'الأولى', 'منتظم','نشط',  'القاهرة',  'مدينة نصر',     '2025-09-01');
INSERT INTO `students` (`first_name`,`last_name`,`national_id`,`birth_date`,`gender`,`phone`,`email`,`dept_id`,`study_year`,`study_type`,`status`,`gov`,`city`,`reg_date`)
  VALUES ('محمود',   'خالد أحمد',     '20003030300003','2000-03-03','ذكر',  '01123456789','mahmoud@email.com', 3,'الثالثة','منتظم','موقوف','الجيزة',   'المهندسين',     '2023-09-01');
INSERT INTO `students` (`first_name`,`last_name`,`national_id`,`birth_date`,`gender`,`phone`,`email`,`dept_id`,`study_year`,`study_type`,`status`,`gov`,`city`,`reg_date`)
  VALUES ('فاطمة',   'عمر سالم',      '20004040400004','2000-04-04','أنثى', '01234567890','fatma@email.com',   1,'الأولى', 'منتظم','نشط',  'الإسكندرية','سيدي بشر',     '2025-09-01');
INSERT INTO `students` (`first_name`,`last_name`,`national_id`,`birth_date`,`gender`,`phone`,`email`,`dept_id`,`study_year`,`study_type`,`status`,`gov`,`city`,`reg_date`)
  VALUES ('يوسف',    'عبدالله مصطفى', '20005050500005','2000-05-05','ذكر',  '01345678901','youssef@email.com', 2,'الثانية','انتساب','موقوف','القاهرة',  'شبرا',          '2024-09-01');
INSERT INTO `students` (`first_name`,`last_name`,`national_id`,`birth_date`,`gender`,`phone`,`email`,`dept_id`,`study_year`,`study_type`,`status`,`gov`,`city`,`reg_date`)
  VALUES ('منى',     'أحمد الشافعي',  '20006060600006','2000-06-06','أنثى', '01456789012','mona@email.com',    3,'الأولى', 'منتظم','نشط',  'الجيزة',   'الدقي',         '2025-09-01');
INSERT INTO `students` (`first_name`,`last_name`,`national_id`,`birth_date`,`gender`,`phone`,`email`,`dept_id`,`study_year`,`study_type`,`status`,`gov`,`city`,`reg_date`)
  VALUES ('عمر',     'سعيد إبراهيم',  '19970707070007','1997-07-07','ذكر',  '01567890123','omar@email.com',    1,'الثالثة','منتظم','نشط',  'القاهرة',  'عين شمس',       '2023-09-01');
INSERT INTO `students` (`first_name`,`last_name`,`national_id`,`birth_date`,`gender`,`phone`,`email`,`dept_id`,`study_year`,`study_type`,`status`,`gov`,`city`,`reg_date`)
  VALUES ('نور',     'محمد خليل',     '20018080800008','2001-08-08','أنثى', '01678901234','nour@email.com',    2,'الثانية','منتظم','نشط',  'القاهرة',  'حلوان',         '2024-09-01');
INSERT INTO `students` (`first_name`,`last_name`,`national_id`,`birth_date`,`gender`,`phone`,`email`,`dept_id`,`study_year`,`study_type`,`status`,`gov`,`city`,`reg_date`)
  VALUES ('كريم',    'علي حسين',      '20019090900009','2001-09-09','ذكر',  '01789012345','karim@email.com',   3,'الأولى', 'انتساب','موقوف','القليوبية','شبين القناطر',  '2025-09-01');
INSERT INTO `students` (`first_name`,`last_name`,`national_id`,`birth_date`,`gender`,`phone`,`email`,`dept_id`,`study_year`,`study_type`,`status`,`gov`,`city`,`reg_date`)
  VALUES ('هبة',     'عبد الرحمن',    '20001010100010','2000-10-10','أنثى', '01890123456','heba@email.com',    1,'الثانية','منتظم','نشط',  'القاهرة',  'مصر الجديدة',  '2024-09-01');

-- ── جدول المحاضرات (subject_id/teacher_id/dept_id بالرجوع لـ schema.sql) ──
INSERT IGNORE INTO `schedule` (`id`,`subject_id`,`teacher_id`,`dept_id`,`study_year`,`day_of_week`,`start_time`,`end_time`,`room`) VALUES
  (1, 1, 1, 1, 'الثانية', 'السبت',    '09:00:00','11:00:00','A101'),  -- نظم المعلومات الإدارية / سامي حسن
  (2, 2, 2, 1, 'الثانية', 'الأحد',    '11:00:00','13:00:00','B202'),  -- قواعد البيانات / ريم علي
  (3, 3, 5, 1, 'الثالثة', 'الاثنين',  '09:00:00','11:00:00','A101'),  -- تحليل وتصميم الأنظمة / طارق محمد
  (4, 4, 3, 2, 'الثانية', 'الثلاثاء', '13:00:00','15:00:00','C303'),  -- محاسبة مالية / هالة منصور
  (5, 5, 1, 1, 'الأولى',  'الأربعاء', '09:00:00','11:00:00','B202'),  -- إحصاء ورياضيات / سامي حسن
  (6, 6, 4, 3, 'الثانية', 'السبت',    '11:00:00','13:00:00','D404'),  -- إدارة الأعمال / خالد فارس
  (7, 7, 4, 3, 'الثالثة', 'الأحد',    '09:00:00','11:00:00','D404');  -- قانون الأعمال / خالد فارس

-- ── حضور (آخر أسبوع) ─────────────────────────────────────────
INSERT IGNORE INTO `attendance` (`student_id`,`subject_id`,`date`,`status`) VALUES
  -- طلاب مادة قواعد البيانات (subject_id=2)
  (1,2,'2026-06-21','حاضر'),(2,2,'2026-06-21','حاضر'),(3,2,'2026-06-21','غائب'),
  (4,2,'2026-06-21','حاضر'),(5,2,'2026-06-21','عذر'), (6,2,'2026-06-21','حاضر'),
  -- طلاب مادة نظم المعلومات الإدارية (subject_id=1)
  (1,1,'2026-06-22','حاضر'),(2,1,'2026-06-22','غائب'),(4,1,'2026-06-22','حاضر'),
  (7,1,'2026-06-22','حاضر'),(8,1,'2026-06-22','حاضر'),(9,1,'2026-06-22','عذر'),
  -- جلسة قديمة (قواعد البيانات)
  (1,2,'2026-06-14','حاضر'),(2,2,'2026-06-14','حاضر'),(3,2,'2026-06-14','حاضر'),
  (4,2,'2026-06-14','غائب'),(5,2,'2026-06-14','حاضر'),(6,2,'2026-06-14','غائب');

-- ── مدفوعات (status يُحسب تلقائياً عبر trigger) ─────────────────
INSERT INTO `payments` (`receipt_no`,`student_id`,`fee_type`,`amount_due`,`amount_paid`,`payment_date`) VALUES
  ('R-0001',1, 'رسوم دراسية',2500.00,2500.00,'2026-08-25'),
  ('R-0002',1, 'رسوم تسجيل', 500.00, 500.00, '2026-08-25'),
  ('R-0003',2, 'رسوم دراسية',2500.00,2500.00,'2026-09-05'),
  ('R-0004',3, 'رسوم دراسية',2500.00,0,      NULL),
  ('R-0005',4, 'رسوم دراسية',2500.00,2500.00,'2026-09-01'),
  ('R-0006',4, 'رسوم تسجيل', 500.00, 500.00, '2026-09-01'),
  ('R-0007',5, 'رسوم دراسية',2500.00,0,      NULL),
  ('R-0008',6, 'رسوم دراسية',2500.00,2500.00,'2026-08-30'),
  ('R-0009',7, 'رسوم دراسية',2500.00,0,      NULL),
  ('R-0010',8, 'رسوم دراسية',2500.00,2500.00,'2026-09-10'),
  ('R-0011',9, 'رسوم دراسية',2500.00,0,      NULL),
  ('R-0012',10,'رسوم دراسية',2500.00,2500.00,'2026-08-20');

-- ── درجات (total و grade_letter بيتحسبوا تلقائياً) ──────────────
INSERT IGNORE INTO `grades` (`student_id`,`subject_id`,`semester`,`midterm`,`final_exam`) VALUES
  (1, 2,'الأول',32,50),
  (2, 2,'الأول',28,44),
  (3, 2,'الأول',22,38),
  (4, 2,'الأول',36,54),
  (5, 2,'الأول',15,28),
  (1, 1,'الأول',30,47),
  (2, 4,'الأول',29,45),
  (6, 6,'الأول',33,51),
  (7, 2,'الأول',27,42),
  (8, 1,'الأول',34,52),
  (9, 6,'الأول',18,30),
  (10,2,'الأول',37,55);

-- ── تحقق ──────────────────────────────────────────────────────
SELECT 'departments' AS tbl, COUNT(*) AS `rows` FROM departments
UNION SELECT 'teachers',  COUNT(*) FROM teachers
UNION SELECT 'subjects',  COUNT(*) FROM subjects
UNION SELECT 'students',  COUNT(*) FROM students
UNION SELECT 'schedule',  COUNT(*) FROM schedule
UNION SELECT 'attendance',COUNT(*) FROM attendance
UNION SELECT 'payments',  COUNT(*) FROM payments
UNION SELECT 'grades',    COUNT(*) FROM grades;
