#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
ASA Institute — Database Setup
يُضيف البيانات التجريبية في MySQL تلقائياً
"""

import subprocess
import sys
import os

MYSQL = r"C:\xampp\mysql\bin\mysql.exe"
SQL_FILE = os.path.join(os.path.dirname(__file__), "database", "seed_data.sql")

def run(msg, cmd):
    print(f"[...] {msg}")
    result = subprocess.run(cmd, capture_output=True, text=True, encoding='utf-8')
    if result.returncode != 0:
        print(f"[ERROR] {result.stderr}")
        return False
    print(f"[ ✓ ] {msg}")
    return True

def main():
    # تحقق من MySQL
    if not os.path.exists(MYSQL):
        print("[ERROR] MySQL مش موجود في C:\\xampp\\mysql\\bin\\")
        print("        تأكد إن XAMPP مثبّت وشغّال")
        sys.exit(1)

    # تحقق من ملف الـ SQL
    if not os.path.exists(SQL_FILE):
        print(f"[ERROR] ملف البيانات مش موجود: {SQL_FILE}")
        sys.exit(1)

    print()
    print("=" * 45)
    print("  ASA Institute — إعداد قاعدة البيانات")
    print("=" * 45)
    print()

    # اقرأ محتوى الـ SQL
    with open(SQL_FILE, 'r', encoding='utf-8') as f:
        sql_content = f.read()

    # شغّل الـ SQL عبر stdin — يتجنب مشاكل المسارات العربية
    print("[...] إدخال البيانات التجريبية...")
    result = subprocess.run(
        [MYSQL, "-u", "root", "--default-character-set=utf8mb4", "asa_institute"],
        input=sql_content,
        capture_output=True,
        text=True,
        encoding='utf-8'
    )
    ok = result.returncode == 0
    if ok:
        print("[ ✓ ] تم إدخال البيانات بنجاح")
    else:
        print(f"[ERR] {result.stderr}")

    if not ok:
        print()
        print("[ERROR] فشل إدخال البيانات.")
        print("        تأكد إن XAMPP شغّال وقاعدة البيانات asa_institute موجودة")
        sys.exit(1)

    print()
    print("=" * 45)
    print("  ✅ تم إعداد قاعدة البيانات بنجاح!")
    print("  الآن شغّل start.bat")
    print("=" * 45)
    print()

if __name__ == "__main__":
    main()
