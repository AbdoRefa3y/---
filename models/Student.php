<?php
/**
 * Student Model — CRUD كامل
 */

require_once __DIR__ . '/../config/database.php';

class Student {
    private PDO $db;

    public function __construct() {
        $this->db = Database::connect();
    }

    // ─────────────────────────────────────────
    // READ
    // ─────────────────────────────────────────

    /** كل الطلاب مع اسم القسم */
    public function getAll(array $filters = []): array {
        $sql = "SELECT s.*, d.name AS department_name
                FROM students s
                JOIN departments d ON d.id = s.dept_id
                WHERE 1=1";
        $params = [];

        if (!empty($filters['search'])) {
            $sql .= " AND (CONCAT(s.first_name,' ',s.last_name) LIKE :search
                       OR s.student_no LIKE :search
                       OR s.national_id LIKE :search)";
            $params['search'] = '%' . $filters['search'] . '%';
        }
        if (!empty($filters['dept_id'])) {
            $sql .= " AND s.dept_id = :dept_id";
            $params['dept_id'] = $filters['dept_id'];
        }
        if (!empty($filters['study_year'])) {
            $sql .= " AND s.study_year = :study_year";
            $params['study_year'] = $filters['study_year'];
        }
        if (!empty($filters['status'])) {
            $sql .= " AND s.status = :status";
            $params['status'] = $filters['status'];
        }

        $sql .= " ORDER BY s.id DESC";

        // Pagination
        $page  = max(1, (int)($filters['page']  ?? 1));
        $limit = max(1, (int)($filters['limit'] ?? 15));
        $offset = ($page - 1) * $limit;

        // Count total
        $countSql = preg_replace('/SELECT .+? FROM/s', 'SELECT COUNT(*) AS total FROM', $sql);
        $countSql = preg_replace('/ORDER BY .+$/s', '', $countSql);
        $countStmt = $this->db->prepare($countSql);
        $countStmt->execute($params);
        $total = (int)$countStmt->fetch()['total'];

        $sql .= " LIMIT :limit OFFSET :offset";
        $stmt = $this->db->prepare($sql);
        foreach ($params as $k => $v) {
            $stmt->bindValue(':' . $k, $v);
        }
        $stmt->bindValue(':limit',  $limit,  PDO::PARAM_INT);
        $stmt->bindValue(':offset', $offset, PDO::PARAM_INT);
        $stmt->execute();

        return [
            'data'       => $stmt->fetchAll(),
            'total'      => $total,
            'page'       => $page,
            'limit'      => $limit,
            'total_pages'=> (int)ceil($total / $limit),
        ];
    }

    /** طالب واحد بالـ ID */
    public function getById(int $id): ?array {
        $stmt = $this->db->prepare(
            "SELECT s.*, d.name AS department_name
             FROM students s
             JOIN departments d ON d.id = s.dept_id
             WHERE s.id = :id LIMIT 1"
        );
        $stmt->execute(['id' => $id]);
        $row = $stmt->fetch();
        return $row ?: null;
    }

    /** طالب بالرقم الدراسي */
    public function getByStudentNo(string $no): ?array {
        $stmt = $this->db->prepare(
            "SELECT s.*, d.name AS department_name
             FROM students s
             JOIN departments d ON d.id = s.dept_id
             WHERE s.student_no = :no LIMIT 1"
        );
        $stmt->execute(['no' => $no]);
        $row = $stmt->fetch();
        return $row ?: null;
    }

    // ─────────────────────────────────────────
    // CREATE
    // ─────────────────────────────────────────

    public function create(array $data): array {
        $this->validate($data);

        $stmt = $this->db->prepare("
            INSERT INTO students
                (first_name, last_name, national_id, birth_date, gender,
                 phone, email, dept_id, study_year, study_type,
                 gov, city, address, reg_date)
            VALUES
                (:first_name, :last_name, :national_id, :birth_date, :gender,
                 :phone, :email, :dept_id, :study_year, :study_type,
                 :gov, :city, :address, :reg_date)
        ");

        $stmt->execute([
            'first_name'  => trim($data['first_name']),
            'last_name'   => trim($data['last_name']),
            'national_id' => trim($data['national_id']),
            'birth_date'  => $data['birth_date']   ?? null,
            'gender'      => $data['gender'],
            'phone'       => $data['phone']        ?? null,
            'email'       => $data['email']        ?? null,
            'dept_id'     => (int)$data['dept_id'],
            'study_year'  => $data['study_year'],
            'study_type'  => $data['study_type']   ?? 'منتظم',
            'gov'         => $data['gov']           ?? null,
            'city'        => $data['city']          ?? null,
            'address'     => $data['address']       ?? null,
            'reg_date'    => $data['reg_date']      ?? date('Y-m-d'),
        ]);

        $newId = (int)$this->db->lastInsertId();
        return $this->getById($newId);
    }

    // ─────────────────────────────────────────
    // UPDATE
    // ─────────────────────────────────────────

    public function update(int $id, array $data): ?array {
        if (!$this->getById($id)) return null;

        $stmt = $this->db->prepare("
            UPDATE students SET
                first_name  = :first_name,
                last_name   = :last_name,
                national_id = :national_id,
                birth_date  = :birth_date,
                gender      = :gender,
                phone       = :phone,
                email       = :email,
                dept_id     = :dept_id,
                study_year  = :study_year,
                study_type  = :study_type,
                status      = :status,
                gov         = :gov,
                city        = :city,
                address     = :address
            WHERE id = :id
        ");

        $stmt->execute([
            'first_name'  => trim($data['first_name']),
            'last_name'   => trim($data['last_name']),
            'national_id' => trim($data['national_id']),
            'birth_date'  => $data['birth_date']   ?? null,
            'gender'      => $data['gender'],
            'phone'       => $data['phone']        ?? null,
            'email'       => $data['email']        ?? null,
            'dept_id'     => (int)$data['dept_id'],
            'study_year'  => $data['study_year'],
            'study_type'  => $data['study_type']   ?? 'منتظم',
            'status'      => $data['status']        ?? 'نشط',
            'gov'         => $data['gov']           ?? null,
            'city'        => $data['city']          ?? null,
            'address'     => $data['address']       ?? null,
            'id'          => $id,
        ]);

        return $this->getById($id);
    }

    // ─────────────────────────────────────────
    // DELETE
    // ─────────────────────────────────────────

    public function delete(int $id): bool {
        if (!$this->getById($id)) return false;
        $stmt = $this->db->prepare("DELETE FROM students WHERE id = :id");
        $stmt->execute(['id' => $id]);
        return $stmt->rowCount() > 0;
    }

    // ─────────────────────────────────────────
    // STATS
    // ─────────────────────────────────────────

    public function getStats(): array {
        $stmt = $this->db->query("
            SELECT
                COUNT(*) AS total,
                SUM(status = 'نشط')     AS active,
                SUM(status = 'موقوف')   AS suspended,
                SUM(status = 'متخرج')   AS graduated,
                SUM(gender  = 'ذكر')    AS male,
                SUM(gender  = 'أنثى')   AS female
            FROM students
        ");
        return $stmt->fetch();
    }

    // ─────────────────────────────────────────
    // VALIDATION
    // ─────────────────────────────────────────

    private function validate(array $data): void {
        $errors = [];

        if (empty(trim($data['first_name'] ?? '')))
            $errors[] = 'الاسم الأول مطلوب';

        if (empty(trim($data['last_name'] ?? '')))
            $errors[] = 'اسم العائلة مطلوب';

        if (!preg_match('/^\d{14}$/', $data['national_id'] ?? ''))
            $errors[] = 'رقم الهوية يجب أن يكون 14 رقم';

        if (!in_array($data['gender'] ?? '', ['ذكر', 'أنثى']))
            $errors[] = 'الجنس غير صحيح';

        if (empty($data['dept_id']))
            $errors[] = 'القسم مطلوب';

        if (!in_array($data['study_year'] ?? '', ['الأولى', 'الثانية', 'الثالثة']))
            $errors[] = 'السنة الدراسية غير صحيحة';

        if (!empty($errors)) {
            http_response_code(422);
            throw new InvalidArgumentException(json_encode([
                'success' => false,
                'message' => 'Validation failed',
                'errors'  => $errors
            ]));
        }
    }
}
