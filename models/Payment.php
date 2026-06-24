<?php
/**
 * Payment Model — إدارة الرسوم والمدفوعات
 */

require_once __DIR__ . '/../config/database.php';

class Payment {
    private PDO $db;

    private const FEE_TYPES = ['رسوم دراسية','رسوم تسجيل','رسوم امتحانات','رسوم مكتبة','غيره'];

    public function __construct() {
        $this->db = Database::connect();
    }

    // ─────────────────────────────────────────
    // READ
    // ─────────────────────────────────────────

    public function getAll(array $filters = []): array {
        $sql = "
            SELECT
                p.*,
                CONCAT(s.first_name,' ',s.last_name) AS student_name,
                s.student_no
            FROM payments p
            JOIN students s ON s.id = p.student_id
            WHERE 1=1
        ";
        $params = [];

        if (!empty($filters['student_id'])) {
            $sql .= " AND p.student_id = :student_id";
            $params['student_id'] = $filters['student_id'];
        }
        if (!empty($filters['fee_type'])) {
            $sql .= " AND p.fee_type = :fee_type";
            $params['fee_type'] = $filters['fee_type'];
        }
        if (!empty($filters['status'])) {
            $sql .= " AND p.status = :status";
            $params['status'] = $filters['status'];
        }
        if (!empty($filters['month'])) {
            // format: 2026-06
            $sql .= " AND DATE_FORMAT(p.payment_date,'%Y-%m') = :month";
            $params['month'] = $filters['month'];
        }
        if (!empty($filters['search'])) {
            $sql .= " AND (CONCAT(s.first_name,' ',s.last_name) LIKE :search
                       OR s.student_no LIKE :search
                       OR p.receipt_no LIKE :search)";
            $params['search'] = '%' . $filters['search'] . '%';
        }

        $sql .= " ORDER BY p.created_at DESC";

        $stmt = $this->db->prepare($sql);
        $stmt->execute($params);
        return $stmt->fetchAll();
    }

    public function getById(int $id): ?array {
        $stmt = $this->db->prepare("
            SELECT p.*, CONCAT(s.first_name,' ',s.last_name) AS student_name, s.student_no
            FROM payments p
            JOIN students s ON s.id = p.student_id
            WHERE p.id = :id LIMIT 1
        ");
        $stmt->execute(['id' => $id]);
        $row = $stmt->fetch();
        return $row ?: null;
    }

    /** كل مدفوعات طالب معين */
    public function getStudentPayments(int $studentId): array {
        $stmt = $this->db->prepare("
            SELECT * FROM payments
            WHERE student_id = :id
            ORDER BY created_at DESC
        ");
        $stmt->execute(['id' => $studentId]);
        return $stmt->fetchAll();
    }

    // ─────────────────────────────────────────
    // CREATE
    // ─────────────────────────────────────────

    public function create(array $data): array {
        $this->validate($data);

        $amountDue  = (float)$data['amount_due'];
        $amountPaid = (float)$data['amount_paid'];
        // status يتحسب تلقائياً في الـ trigger لكن نحسبه هنا كـ fallback
        $status = $amountPaid >= $amountDue ? 'مدفوع'
                : ($amountPaid > 0 ? 'جزئي' : 'متأخر');

        $stmt = $this->db->prepare("
            INSERT INTO payments
                (receipt_no, student_id, fee_type, amount_due, amount_paid,
                 payment_method, payment_date, status, notes, created_by)
            VALUES
                (:receipt_no, :student_id, :fee_type, :amount_due, :amount_paid,
                 :payment_method, :payment_date, :status, :notes, :created_by)
        ");

        $stmt->execute([
            'receipt_no'     => $this->generateReceiptNo(),
            'student_id'     => (int)$data['student_id'],
            'fee_type'       => $data['fee_type'],
            'amount_due'     => $amountDue,
            'amount_paid'    => $amountPaid,
            'payment_method' => $data['payment_method'] ?? 'كاش',
            'payment_date'   => $amountPaid > 0 ? ($data['payment_date'] ?? date('Y-m-d')) : null,
            'status'         => $status,
            'notes'          => $data['notes'] ?? null,
            'created_by'     => $data['created_by'] ?? null,
        ]);

        return $this->getById((int)$this->db->lastInsertId());
    }

    // ─────────────────────────────────────────
    // UPDATE (دفعة جزئية إضافية)
    // ─────────────────────────────────────────

    public function addPartialPayment(int $id, float $amount, string $method = 'كاش'): ?array {
        $payment = $this->getById($id);
        if (!$payment) return null;

        $newPaid = (float)$payment['amount_paid'] + $amount;
        $newPaid = min($newPaid, (float)$payment['amount_due']); // لا تتجاوز المطلوب
        $status  = $newPaid >= (float)$payment['amount_due'] ? 'مدفوع' : 'جزئي';

        $stmt = $this->db->prepare("
            UPDATE payments SET
                amount_paid    = :amount_paid,
                payment_method = :method,
                payment_date   = :date,
                status         = :status
            WHERE id = :id
        ");
        $stmt->execute([
            'amount_paid' => $newPaid,
            'method'      => $method,
            'date'        => date('Y-m-d'),
            'status'      => $status,
            'id'          => $id,
        ]);

        return $this->getById($id);
    }

    // ─────────────────────────────────────────
    // STATS
    // ─────────────────────────────────────────

    public function getMonthlyStats(?string $month = null): array {
        $month = $month ?? date('Y-m');
        $stmt = $this->db->prepare("
            SELECT
                SUM(amount_paid)                       AS collected,
                SUM(amount_due)                        AS billed,
                SUM(amount_due - amount_paid)          AS outstanding,
                COUNT(*)                               AS transactions,
                SUM(status = 'مدفوع')                 AS fully_paid,
                SUM(status = 'جزئي')                  AS partial,
                SUM(status = 'متأخر')                 AS overdue
            FROM payments
            WHERE DATE_FORMAT(COALESCE(payment_date, created_at), '%Y-%m') = :month
        ");
        $stmt->execute(['month' => $month]);
        return $stmt->fetch();
    }

    // ─────────────────────────────────────────
    // HELPERS
    // ─────────────────────────────────────────

    private function generateReceiptNo(): string {
        $prefix = 'PAY-' . date('Y') . '-';
        $stmt   = $this->db->query(
            "SELECT MAX(CAST(SUBSTRING(receipt_no, " . (strlen($prefix) + 1) . ") AS UNSIGNED)) AS last_num
             FROM payments WHERE receipt_no LIKE '" . $prefix . "%'"
        );
        $lastNum = (int)($stmt->fetch()['last_num'] ?? 0);
        return $prefix . str_pad($lastNum + 1, 4, '0', STR_PAD_LEFT);
    }

    // ─────────────────────────────────────────
    // VALIDATION
    // ─────────────────────────────────────────

    private function validate(array $data): void {
        $errors = [];

        if (empty($data['student_id']))              $errors[] = 'الطالب مطلوب';
        if (!in_array($data['fee_type'] ?? '', self::FEE_TYPES)) $errors[] = 'نوع الرسوم غير صحيح';
        if (empty($data['amount_due']) || (float)$data['amount_due'] <= 0)
            $errors[] = 'المبلغ المطلوب يجب أن يكون أكبر من صفر';
        if (!isset($data['amount_paid']) || (float)$data['amount_paid'] < 0)
            $errors[] = 'المبلغ المدفوع غير صحيح';
        if ((float)($data['amount_paid'] ?? 0) > (float)($data['amount_due'] ?? 0))
            $errors[] = 'المبلغ المدفوع لا يمكن أن يتجاوز المطلوب';

        if (!empty($errors)) {
            http_response_code(422);
            throw new InvalidArgumentException(json_encode([
                'success' => false,
                'errors'  => $errors
            ]));
        }
    }
}
