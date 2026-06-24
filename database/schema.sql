-- ============================================================
--  معهد ASA — قاعدة البيانات
--  نظام إدارة معهد نظم ومعلومات إدارية (NCI)
--  مشروع التخرج — جاهز للـ PHP + MySQL
-- ============================================================

SET NAMES 'utf8mb4';
SET CHARACTER SET utf8mb4;

CREATE DATABASE IF NOT EXISTS `asa_institute`
  DEFAULT CHARACTER SET utf8mb4
  DEFAULT COLLATE utf8mb4_unicode_ci;

USE `asa_institute`;

-- ============================================================
-- 1. جدول المستخدمين (الإدارة)
-- ============================================================
CREATE TABLE `users` (
  `id`         INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  `name`       VARCHAR(100)  NOT NULL,
  `email`      VARCHAR(150)  NOT NULL UNIQUE,
  `password`   VARCHAR(255)  NOT NULL,           -- bcrypt hash
  `role`       ENUM('admin','staff','teacher') NOT NULL DEFAULT 'staff',
  `is_active`  TINYINT(1)    NOT NULL DEFAULT 1,
  `created_at` TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ============================================================
-- 2. جدول الأقسام
-- ============================================================
CREATE TABLE `departments` (
  `id`         INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  `name`       VARCHAR(100)  NOT NULL,
  `code`       VARCHAR(20)   NOT NULL UNIQUE,
  `head_name`  VARCHAR(100),
  `created_at` TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

INSERT INTO `departments` (`name`, `code`) VALUES
  ('نظم معلومات',  'IS'),
  ('محاسبة',        'ACC'),
  ('إدارة أعمال',   'BUS');

-- ============================================================
-- 3. جدول الطلاب
-- ============================================================
CREATE TABLE `students` (
  `id`           INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  `student_no`   VARCHAR(10)   NOT NULL UNIQUE,           -- 00001
  `first_name`   VARCHAR(60)   NOT NULL,
  `last_name`    VARCHAR(60)   NOT NULL,
  `national_id`  CHAR(14)      NOT NULL UNIQUE,
  `birth_date`   DATE,
  `gender`       ENUM('ذكر','أنثى') NOT NULL,
  `phone`        VARCHAR(15),
  `email`        VARCHAR(150),
  `dept_id`      INT UNSIGNED  NOT NULL,
  `study_year`   ENUM('الأولى','الثانية','الثالثة') NOT NULL,
  `study_type`   ENUM('منتظم','انتساب')  NOT NULL DEFAULT 'منتظم',
  `status`       ENUM('نشط','موقوف','متخرج') NOT NULL DEFAULT 'نشط',
  `gov`          VARCHAR(60),
  `city`         VARCHAR(60),
  `address`      TEXT,
  `reg_date`     DATE          NOT NULL DEFAULT (CURRENT_DATE),
  `created_at`   TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at`   TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  CONSTRAINT `fk_student_dept` FOREIGN KEY (`dept_id`) REFERENCES `departments`(`id`)
) ENGINE=InnoDB;

-- Auto-generate student_no via trigger
DELIMITER $$
CREATE TRIGGER `before_insert_student`
BEFORE INSERT ON `students`
FOR EACH ROW
BEGIN
  DECLARE next_id INT;
  SELECT AUTO_INCREMENT INTO next_id
  FROM information_schema.TABLES
  WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'students';
  SET NEW.student_no = LPAD(next_id, 5, '0');
END$$
DELIMITER ;

-- ============================================================
-- 4. جدول المواد الدراسية
-- ============================================================
CREATE TABLE `subjects` (
  `id`          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  `name`        VARCHAR(150)  NOT NULL,
  `code`        VARCHAR(20)   NOT NULL UNIQUE,
  `dept_id`     INT UNSIGNED  NOT NULL,
  `study_year`  ENUM('الأولى','الثانية','الثالثة') NOT NULL,
  `credits`     TINYINT UNSIGNED NOT NULL DEFAULT 3,
  `created_at`  TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT `fk_subject_dept` FOREIGN KEY (`dept_id`) REFERENCES `departments`(`id`)
) ENGINE=InnoDB;

INSERT INTO `subjects` (`name`, `code`, `dept_id`, `study_year`, `credits`) VALUES
  ('نظم المعلومات الإدارية',  'MIS301', 1, 'الثانية', 3),
  ('قواعد البيانات',           'DB302',  1, 'الثانية', 3),
  ('تحليل وتصميم الأنظمة',    'SA303',  1, 'الثالثة', 3),
  ('محاسبة مالية',             'ACC201', 2, 'الثانية', 3),
  ('إحصاء ورياضيات',          'STAT101',1, 'الأولى',  3),
  ('إدارة الأعمال',            'BUS201', 3, 'الثانية', 3),
  ('قانون الأعمال',            'LAW301', 3, 'الثالثة', 2);

-- ============================================================
-- 5. جدول المدرسين
-- ============================================================
CREATE TABLE `teachers` (
  `id`         INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  `name`       VARCHAR(100)  NOT NULL,
  `title`      VARCHAR(50),                               -- د. / م.
  `email`      VARCHAR(150),
  `phone`      VARCHAR(15),
  `dept_id`    INT UNSIGNED,
  `created_at` TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT `fk_teacher_dept` FOREIGN KEY (`dept_id`) REFERENCES `departments`(`id`)
) ENGINE=InnoDB;

INSERT INTO `teachers` (`name`, `title`, `dept_id`) VALUES
  ('سامي حسن',    'د.', 1),
  ('ريم علي',     'د.', 1),
  ('هالة منصور',  'د.', 2),
  ('خالد فارس',   'د.', 3),
  ('طارق محمد',   'م.', 1),
  ('نادية سليم',  'د.', 2);

-- ============================================================
-- 6. جدول الجدول الدراسي
-- ============================================================
CREATE TABLE `schedule` (
  `id`           INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  `subject_id`   INT UNSIGNED  NOT NULL,
  `teacher_id`   INT UNSIGNED  NOT NULL,
  `dept_id`      INT UNSIGNED  NOT NULL,
  `study_year`   ENUM('الأولى','الثانية','الثالثة') NOT NULL,
  `day_of_week`  ENUM('السبت','الأحد','الاثنين','الثلاثاء','الأربعاء','الخميس') NOT NULL,
  `start_time`   TIME          NOT NULL,
  `end_time`     TIME          NOT NULL,
  `room`         VARCHAR(50),
  `lecture_type` ENUM('نظري','عملي','سيمنار') NOT NULL DEFAULT 'نظري',
  `semester`     VARCHAR(50)   NOT NULL DEFAULT 'الفصل الأول 2025-2026',
  `created_at`   TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT `fk_sched_subj`    FOREIGN KEY (`subject_id`)  REFERENCES `subjects`(`id`),
  CONSTRAINT `fk_sched_teacher` FOREIGN KEY (`teacher_id`)  REFERENCES `teachers`(`id`),
  CONSTRAINT `fk_sched_dept`    FOREIGN KEY (`dept_id`)     REFERENCES `departments`(`id`)
) ENGINE=InnoDB;

-- ============================================================
-- 7. جدول الحضور والغياب
-- ============================================================
CREATE TABLE `attendance` (
  `id`           INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  `student_id`   INT UNSIGNED  NOT NULL,
  `subject_id`   INT UNSIGNED  NOT NULL,
  `date`         DATE          NOT NULL,
  `status`       ENUM('حاضر','غائب','عذر') NOT NULL DEFAULT 'حاضر',
  `noted_by`     INT UNSIGNED,                            -- user_id
  `created_at`   TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY `uq_att` (`student_id`, `subject_id`, `date`),
  CONSTRAINT `fk_att_student` FOREIGN KEY (`student_id`) REFERENCES `students`(`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_att_subject` FOREIGN KEY (`subject_id`) REFERENCES `subjects`(`id`),
  CONSTRAINT `fk_att_user`    FOREIGN KEY (`noted_by`)   REFERENCES `users`(`id`)
) ENGINE=InnoDB;

-- ============================================================
-- 8. جدول الرسوم والمدفوعات
-- ============================================================
CREATE TABLE `payments` (
  `id`             INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  `receipt_no`     VARCHAR(20)    NOT NULL UNIQUE,
  `student_id`     INT UNSIGNED   NOT NULL,
  `fee_type`       ENUM('رسوم دراسية','رسوم تسجيل','رسوم امتحانات','رسوم مكتبة','غيره') NOT NULL,
  `amount_due`     DECIMAL(10,2)  NOT NULL,
  `amount_paid`    DECIMAL(10,2)  NOT NULL DEFAULT 0,
  `payment_method` ENUM('كاش','تحويل بنكي','بطاقة ائتمان') NOT NULL DEFAULT 'كاش',
  `payment_date`   DATE,
  `status`         ENUM('مدفوع','جزئي','متأخر') NOT NULL DEFAULT 'متأخر',
  `notes`          TEXT,
  `created_by`     INT UNSIGNED,
  `created_at`     TIMESTAMP      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at`     TIMESTAMP      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  CONSTRAINT `fk_pay_student` FOREIGN KEY (`student_id`)  REFERENCES `students`(`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_pay_user`    FOREIGN KEY (`created_by`)  REFERENCES `users`(`id`)
) ENGINE=InnoDB;

-- Auto-set payment status
DELIMITER $$
CREATE TRIGGER `before_insert_payment`
BEFORE INSERT ON `payments`
FOR EACH ROW
BEGIN
  IF NEW.amount_paid >= NEW.amount_due THEN
    SET NEW.status = 'مدفوع';
  ELSEIF NEW.amount_paid > 0 THEN
    SET NEW.status = 'جزئي';
  ELSE
    SET NEW.status = 'متأخر';
  END IF;
END$$
DELIMITER ;

-- ============================================================
-- 9. جدول الدرجات / النتائج
-- ============================================================
CREATE TABLE `grades` (
  `id`          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  `student_id`  INT UNSIGNED   NOT NULL,
  `subject_id`  INT UNSIGNED   NOT NULL,
  `semester`    VARCHAR(50)    NOT NULL DEFAULT 'الفصل الأول 2025-2026',
  `midterm`     DECIMAL(5,2)   DEFAULT NULL,              -- /40
  `final_exam`  DECIMAL(5,2)   DEFAULT NULL,              -- /60
  `total`       DECIMAL(5,2)   GENERATED ALWAYS AS (COALESCE(`midterm`,0) + COALESCE(`final_exam`,0)) STORED,
  `grade_letter` CHAR(1)       GENERATED ALWAYS AS (
    CASE
      WHEN (COALESCE(`midterm`,0)+COALESCE(`final_exam`,0)) >= 90 THEN 'A'
      WHEN (COALESCE(`midterm`,0)+COALESCE(`final_exam`,0)) >= 80 THEN 'B'
      WHEN (COALESCE(`midterm`,0)+COALESCE(`final_exam`,0)) >= 70 THEN 'C'
      WHEN (COALESCE(`midterm`,0)+COALESCE(`final_exam`,0)) >= 60 THEN 'D'
      ELSE 'F'
    END
  ) STORED,
  `entered_by`  INT UNSIGNED,
  `created_at`  TIMESTAMP      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at`  TIMESTAMP      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY `uq_grade` (`student_id`, `subject_id`, `semester`),
  CONSTRAINT `fk_grade_student` FOREIGN KEY (`student_id`) REFERENCES `students`(`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_grade_subject` FOREIGN KEY (`subject_id`) REFERENCES `subjects`(`id`),
  CONSTRAINT `fk_grade_user`    FOREIGN KEY (`entered_by`) REFERENCES `users`(`id`)
) ENGINE=InnoDB;

-- ============================================================
-- 10. Views مفيدة
-- ============================================================

-- ملخص كل طالب
CREATE OR REPLACE VIEW `v_student_summary` AS
SELECT
  s.id,
  s.student_no,
  CONCAT(s.first_name, ' ', s.last_name) AS full_name,
  d.name   AS department,
  s.study_year,
  s.status,
  -- نسبة الحضور
  (SELECT ROUND(SUM(a.status='حاضر') / COUNT(*) * 100, 1)
   FROM attendance a WHERE a.student_id = s.id) AS attendance_pct,
  -- إجمالي المدفوع
  (SELECT COALESCE(SUM(p.amount_paid),0)
   FROM payments p WHERE p.student_id = s.id) AS total_paid,
  -- متوسط الدرجات
  (SELECT ROUND(AVG(g.total),1)
   FROM grades g WHERE g.student_id = s.id) AS avg_grade
FROM students s
JOIN departments d ON d.id = s.dept_id;

-- إيرادات الشهر
CREATE OR REPLACE VIEW `v_monthly_revenue` AS
SELECT
  DATE_FORMAT(payment_date, '%Y-%m') AS month,
  SUM(amount_paid)                   AS collected,
  SUM(amount_due)                    AS billed,
  SUM(amount_due - amount_paid)      AS outstanding,
  COUNT(*)                           AS transactions
FROM payments
GROUP BY month
ORDER BY month DESC;

-- ============================================================
-- الانتهاء
-- ============================================================
