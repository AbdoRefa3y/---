<?php
/**
 * Attendance Model — تسجيل وعرض الحضور والغياب
 */

require_once __DIR__ . '/../config/database.php';

class Attendance {
    private PDO $db;

    public function __construct() {
        $this->db = Database::connect();
    }

    // ─────────────────────────────────────────
    // تسجيل حضور يوم كامل (bulk)
    // ─────────────────────────────────────────

    /**
     * يستقبل array من [student_id, status]
     * ويعمل INSERT OR UPDATE (UPSERT) لكل طالب
     */
    public function markBulk(array $records, int $subjectId, string $date, int $userId = null): array {
        if (empty($records)) {
            throw new InvalidArgumentException('لا يوجد سجلات للحفظ');
        }

        $stmt = $this->db->prepare("
            INSERT INTO attendance (student_id, subject_id, date, status, noted_by)
            VALUES (:student_id, :subject_id, :date, :status, :noted_by)
            ON DUPLICATE KEY UPDATE
                status   = VALUES(status),
                noted_by = VALUES(noted_by)
        ");

        $saved = 0;
        foreach ($records as $rec) {
            $stmt->execute([
                'student_id' => (int)$rec['student_id'],
                'subject_id' => $subjectId,
                'date'       => $date,
                'status'     => $rec['status'] ?? 'حاضر',
                'noted_by'   => $userId,
            ]);
            $saved++;
        }

        return [
            'saved'      => $saved,
            'subject_id' => $subjectId,
            'date'       => $date,
        ];
    }

    // ─────────────────────────────────────────
    // جلب كشف حضور يوم معين
    // ─────────────────────────────────────────

    public function getSheet(int $subjectId, string $date): array {
        $stmt = $this->db->prepare("
            SELECT
                s.id AS student_id,
                s.student_no,
                CONCAT(s.first_name,' ',s.last_name) AS full_name,
                d.name AS department,
                COALESCE(a.status, 'غائب') AS status
            FROM students s
            JOIN departments d ON d.id = s.dept_id
            LEFT JOIN attendance a
                ON a.student_id = s.id
                AND a.subject_id = :subject_id
                AND a.date = :date
            WHERE s.status = 'نشط'
            ORDER BY s.student_no
        ");
        $stmt->execute(['subject_id' => $subjectId, 'date' => $date]);
        return $stmt->fetchAll();
    }

    // ─────────────────────────────────────────
    // تقرير حضور طالب
    // ─────────────────────────────────────────

    public function getStudentReport(int $studentId, ?int $subjectId = null): array {
        $sql = "
            SELECT
                sub.name AS subject_name,
                COUNT(*) AS total_sessions,
                SUM(a.status = 'حاضر') AS present,
                SUM(a.status = 'غائب') AS absent,
                SUM(a.status = 'عذر')  AS excused,
                ROUND(SUM(a.status = 'حاضر') / COUNT(*) * 100, 1) AS attendance_pct
            FROM attendance a
            JOIN subjects sub ON sub.id = a.subject_id
            WHERE a.student_id = :student_id
        ";
        $params = ['student_id' => $studentId];

        if ($subjectId) {
            $sql .= " AND a.subject_id = :subject_id";
            $params['subject_id'] = $subjectId;
        }

        $sql .= " GROUP BY a.subject_id ORDER BY subject_name";
        $stmt = $this->db->prepare($sql);
        $stmt->execute($params);
        return $stmt->fetchAll();
    }

    // ─────────────────────────────────────────
    // تقرير حضور كل الطلاب (للإدارة)
    // ─────────────────────────────────────────

    public function getSummaryReport(array $filters = []): array {
        $sql = "
            SELECT
                s.id AS student_id,
                s.student_no,
                CONCAT(s.first_name,' ',s.last_name) AS full_name,
                d.name AS department,
                COUNT(a.id) AS total_sessions,
                SUM(a.status = 'حاضر') AS present,
                SUM(a.status = 'غائب') AS absent,
                SUM(a.status = 'عذر')  AS excused,
                ROUND(SUM(a.status = 'حاضر') / NULLIF(COUNT(a.id),0) * 100, 1) AS attendance_pct
            FROM students s
            JOIN departments d ON d.id = s.dept_id
            LEFT JOIN attendance a ON a.student_id = s.id
        ";
        $params = [];
        $where  = [];

        if (!empty($filters['dept_id'])) {
            $where[] = "s.dept_id = :dept_id";
            $params['dept_id'] = $filters['dept_id'];
        }
        if (!empty($filters['subject_id'])) {
            $where[] = "a.subject_id = :subject_id";
            $params['subject_id'] = $filters['subject_id'];
        }
        if (!empty($filters['from_date'])) {
            $where[] = "a.date >= :from_date";
            $params['from_date'] = $filters['from_date'];
        }
        if (!empty($filters['to_date'])) {
            $where[] = "a.date <= :to_date";
            $params['to_date'] = $filters['to_date'];
        }

        if ($where) $sql .= " WHERE " . implode(' AND ', $where);
        $sql .= " GROUP BY s.id ORDER BY attendance_pct ASC";

        $stmt = $this->db->prepare($sql);
        $stmt->execute($params);
        return $stmt->fetchAll();
    }

    // ─────────────────────────────────────────
    // الطلاب بخطر (أقل من 75%)
    // ─────────────────────────────────────────

    public function getAtRisk(float $threshold = 75.0): array {
        $stmt = $this->db->query("
            SELECT
                s.student_no,
                CONCAT(s.first_name,' ',s.last_name) AS full_name,
                d.name AS department,
                ROUND(SUM(a.status='حاضر') / COUNT(*) * 100, 1) AS attendance_pct
            FROM attendance a
            JOIN students s ON s.id = a.student_id
            JOIN departments d ON d.id = s.dept_id
            GROUP BY s.id
            HAVING attendance_pct < " . (float)$threshold . "
            ORDER BY attendance_pct ASC
        ");
        return $stmt->fetchAll();
    }
}
