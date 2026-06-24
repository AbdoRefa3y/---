<?php
/**
 * ASA Institute — Database Configuration
 * PDO Connection using Singleton pattern
 */

define('DB_HOST', 'localhost');
define('DB_NAME', 'asa_institute');
define('DB_USER', 'root');
define('DB_PASS', '');          // XAMPP default — change in production
define('DB_CHARSET', 'utf8mb4');

class Database {
    private static ?PDO $instance = null;

    public static function connect(): PDO {
        if (self::$instance === null) {
            $dsn = "mysql:host=" . DB_HOST
                 . ";dbname=" . DB_NAME
                 . ";charset=" . DB_CHARSET;

            $options = [
                PDO::ATTR_ERRMODE            => PDO::ERRMODE_EXCEPTION,
                PDO::ATTR_DEFAULT_FETCH_MODE => PDO::FETCH_ASSOC,
                PDO::ATTR_EMULATE_PREPARES   => false,
            ];

            try {
                self::$instance = new PDO($dsn, DB_USER, DB_PASS, $options);
            } catch (PDOException $e) {
                // في الإنتاج: log الخطأ ولا تعرضه للمستخدم
                http_response_code(500);
                die(json_encode([
                    'success' => false,
                    'message' => 'Database connection failed',
                    'error'   => $e->getMessage()   // أزله في الإنتاج
                ]));
            }
        }
        return self::$instance;
    }

    // منع الـ cloning والـ instantiation
    private function __construct() {}
    private function __clone() {}
}
