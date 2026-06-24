<?php
/**
 * Schedule Model — إدارة الجدول الدراسي الأسبوعي
 */

require_once __DIR__ . '/../config/database.php';

class Schedule {
    private PDO $db;

    private const DAYS = ['السبت','الأحد','الاثنين','الثلاثاء','الأربعاء','الخميس'];

    public function __construct() {
        $this->db = Database::connect();
    }

    // ─────────────────────────────────────────
    // READ
    // ─────────────────────────────────────────

    /** جدول أسبوعي كامل مع فلترة */
    public function getWeeklyGrid(array $filters = []): array {
        $sql = "
            SELECT
                sc.*,
                sub.name  AS subject_name,
                sub.code  AS subject_code,
                t.name    AS teacher_name,
                t.title   AS teacher_title,
                d.name    AS dept_name
            FROM schedule sc
            JOIN subjects     sub ON sub.id = sc.subject_id
            JOIN teachers     t   ON t.id   = sc.teacher_id
            JOIN departments  d   ON d.id   = sc.dept_id
            WHERE 1=1
        ";
        $params = [];

        if (!empty($filters['dept_id'])) {
            $sql .= " AND sc.dept_id = :dept_id";
            $params['dept_id'] = $filters['dept_id'];
        }
        if (!empty($filters['study_year'])) {
            $sql .= " AND sc.study_year = :study_year";
            $params['study_year'] = $filters['study_year'];
        }
        if (!empty($filters['semester'])) {
            $sql .= " AND sc.semester = :semester";
            $params['semester'] = $filters['semester'];
        }
        if (!empty($filters['teacher_id'])) {
            $sql .= " AND sc.teacher_id = :teacher_id";
            $params['teacher_id'] = $filters['teacher_id'];
        }

        $sql .= " ORDER BY FIELD(sc.day_of_week, " 
             . implode(',', array_map(fn($d) => "'" . $d . "'", self::DAYS))
             . "), sc.start_time";

        $stmt = $this->db->prepare($sql);
        $stmt->execute($params);
        $rows = $stmt->fetchAll();

        // تحويل النتيجة لـ grid: [day => [slots]]
        $grid = [];
        foreach (self::DAYS as $day) $grid[$day] = [];
        foreach ($rows as $row) {
            $grid[$row['day_of_week']][] = $row;
        }
        return $grid;
    }

    /** محاضرة واحدة */
    public function getById(int $id): ?array {
        $stmt = $this->db->prepare("
            SELECT sc.*, sub.name AS subject_name, t.name AS teacher_name, d.name AS dept_name
            FROM schedule sc
            JOIN subjects    sub ON sub.id = sc.subject_id
            JOIN teachers    t   ON t.id   = sc.teacher_id
            JOIN departments d   ON d.id   = sc.dept_id
            WHERE sc.id = :id LIMIT 1
        ");
        $stmt->execute(['id' => $id]);
        $row = $stmt->fetch();
        return $row ?: null;
    }

    // ─────────────────────────────────────────
    // CREATE
    // ─────────────────────────────────────────

    public function create(array $data): array {
        $this->validate($data);
        $this->checkConflict($data);

        $stmt = $this->db->prepare("
            INSERT INTO schedule
                (subject_id, teacher_id, dept_id, study_year, day_of_week,
                 start_time, end_time, room, lecture_type, semester)
            VALUES
                (:subject_id, :teacher_id, :dept_id, :study_year, :day_of_week,
                 :start_time, :end_time, :room, :lecture_type, :semester)
        ");

        $stmt->execute([
            'subject_id'   => (int)$data['subject_id'],
            'teacher_id'   => (int)$data['teacher_id'],
            'dept_id'      => (int)$data['dept_id'],
            'study_year'   => $data['study_year'],
            'day_of_week'  => $data['day_of_week'],
            'start_time'   => $data['start_time'],
            'end_time'     => $data['end_time'],
            'room'         => $data['room']          ?? null,
            'lecture_type' => $data['lecture_type']  ?? 'نظري',
            'semester'     => $data['semester']      ?? 'الفصل الأول 2025-2026',
        ]);

        return $this->getById((int)$this->db->lastInsertId());
    }

    // ─────────────────────────────────────────
    // UPDATE
    // ─────────────────────────────────────────

    public function update(int $id, array $data): ?array {
        if (!$this->getById($id)) return null;
        $this->validate($data);
        $this->checkConflict($data, $id);

        $stmt = $this->db->prepare("
            UPDATE schedule SET
                subject_id   = :subject_id,
                teacher_id   = :teacher_id,
                dept_id      = :dept_id,
                study_year   = :study_year,
                day_of_week  = :day_of_week,
                start_time   = :start_time,
                end_time     = :end_time,
                room         = :room,
                lecture_type = :lecture_type,
                semester     = :semester
            WHERE id = :id
        ");

        $stmt->execute([
            'subject_id'   => (int)$data['subject_id'],
            'teacher_id'   => (int)$data['teacher_id'],
            'dept_id'      => (int)$data['dept_id'],
            'study_year'   => $data['study_year'],
            'day_of_week'  => $data['day_of_week'],
            'start_time'   => $data['start_time'],
            'end_time'     => $data['end_time'],
            'room'         => $data['room']         ?? null,
            'lecture_type' => $data['lecture_type'] ?? 'نظري',
            'semester'     => $data['semester']     ?? 'الفصل الأول 2025-2026',
            'id'           => $id,
        ]);

        return $this->getById($id);
    }

    // ─────────────────────────────────────────
    // DELETE
    // ─────────────────────────────────────────

    public function delete(int $id): bool {
        $stmt = $this->db->prepare("DELETE FROM schedule WHERE id = :id");
        $stmt->execute(['id' => $id]);
        return $stmt->rowCount() > 0;
    }

    // ─────────────────────────────────────────
    // CONFLICT CHECK — نفس القاعة أو الأستاذ في نفس الوقت
    // ─────────────────────────────────────────

    private function checkConflict(array $data, int $excludeId = 0): void {
        $stmt = $this->db->prepare("
            SELECT id FROM schedule
            WHERE day_of_week = :day
              AND semester    = :semester
              AND id         != :exclude
              AND start_time  < :end_time
              AND end_time    > :start_time
              AND (teacher_id = :teacher_id OR room = :room)
            LIMIT 1
        ");
        $stmt->execute([
            'day'        => $data['day_of_week'],
            'semester'   => $data['semester']  ?? 'الفصل الأول 2025-2026',
            'exclude'    => $excludeId,
            'start_time' => $data['start_time'],
            'end_time'   => $data['end_time'],
            'teacher_id' => (int)$data['teacher_id'],
            'room'       => $data['room'] ?? '',
        ]);

        if ($stmt->fetch()) {
            http_response_code(409);
            throw new RuntimeException(json_encode([
                'success' => false,
                'message' => 'يوجد تعارض في الجدول — نفس القاعة أو الأستاذ في هذا الوقت'
            ]));
        }
    }

    // ─────────────────────────────────────────
    // VALIDATION
    // ─────────────────────────────────────────

    private function validate(array $data): void {
        $errors = [];

        if (empty($data['subject_id']))  $errors[] = 'المادة مطلوبة';
        if (empty($data['teacher_id']))  $errors[] = 'الأستاذ مطلوب';
        if (empty($data['dept_id']))     $errors[] = 'القسم مطلوب';
        if (empty($data['study_year']))  $errors[] = 'السنة الدراسية مطلوبة';
        if (!in_array($data['day_of_week'] ?? '', self::DAYS))
            $errors[] = 'اليوم غير صحيح';
        if (empty($data['start_time']))  $errors[] = 'وقت البداية مطلوب';
        if (empty($data['end_time']))    $errors[] = 'وقت النهاية مطلوب';
        if (($data['start_time'] ?? '') >= ($data['end_time'] ?? ''))
            $errors[] = 'وقت النهاية يجب أن يكون بعد وقت البداية';

        if (!empty($errors)) {
            http_response_code(422);
            throw new InvalidArgumentException(json_encode([
                'success' => false,
                'errors'  => $errors
            ]));
        }
    }
}
