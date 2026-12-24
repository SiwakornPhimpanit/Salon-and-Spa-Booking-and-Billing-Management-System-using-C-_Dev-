"""Tests SQLite constraints without the .NET SDK; not a replacement for dotnet test."""
from pathlib import Path
import sqlite3
import unittest

class SchemaTest(unittest.TestCase):
    def setUp(self):
        self.db = sqlite3.connect(":memory:")
        self.db.executescript((Path(__file__).resolve().parents[1] / "Data/schema.sql").read_text())
        self.db.execute("INSERT INTO users(username,full_name,password_hash,role,security_stamp) VALUES ('test','Test','placeholder','ADMIN','one')")
        self.db.execute("INSERT INTO customers(code,full_name,phone) VALUES ('CUST-1','Test','0800000001')")
        self.db.execute("INSERT INTO services(code,name,category,duration,price) VALUES ('SVC-1','Hair','Hair',45,35000)")
        self.db.execute("INSERT INTO staff(code,full_name,specialty) VALUES ('STF-1','Test','Hair')")
    def tearDown(self):
        self.db.close()
    def test_foreign_keys(self):
        self.assertEqual(self.db.execute("PRAGMA foreign_keys").fetchone()[0], 1)
        self.assertEqual(self.db.execute("PRAGMA foreign_key_check").fetchall(), [])
        with self.assertRaises(sqlite3.IntegrityError):
            self.db.execute("INSERT INTO appointments(code,customer_id,service_id,staff_id,date,start_time,end_time,price,duration,created_by) VALUES ('A',99,1,1,'2099-01-01','09:00','09:45',35000,45,1)")
    def test_unique_phone(self):
        with self.assertRaises(sqlite3.IntegrityError):
            self.db.execute("INSERT INTO customers(code,full_name,phone) VALUES ('CUST-2','Test2','0800000001')")
    def test_duration_constraint(self):
        with self.assertRaises(sqlite3.IntegrityError):
            self.db.execute("INSERT INTO services(code,name,category,duration,price) VALUES ('SVC-2','Other','Hair',11,35000)")
    def test_invoice_and_payment_constraints(self):
        self.db.execute("INSERT INTO appointments(code,customer_id,service_id,staff_id,date,start_time,end_time,price,duration,created_by,status) VALUES ('A',1,1,1,'2099-01-01','09:00','09:45',35000,45,1,'COMPLETED')")
        self.db.execute("INSERT INTO invoices(number,appointment_id,customer_id,subtotal,total,status) VALUES ('I',1,1,35000,35000,'UNPAID')")
        with self.assertRaises(sqlite3.IntegrityError):
            self.db.execute("INSERT INTO invoices(number,appointment_id,customer_id,subtotal,total,status) VALUES ('I2',1,1,35000,35000,'UNPAID')")
        with self.assertRaises(sqlite3.IntegrityError):
            self.db.execute("UPDATE invoices SET amount_paid=35001 WHERE id=1")
        with self.assertRaises(sqlite3.IntegrityError):
            self.db.execute("INSERT INTO payments(receipt_number,invoice_id,amount,method,created_by) VALUES ('R',1,-1,'CASH',1)")
    def test_empty_packaged_db(self):
        path = Path(__file__).resolve().parents[1] / "Database/bloomcare.db"
        if not path.exists():
            self.skipTest("Packaged database not present")
        with sqlite3.connect(path) as db:
            self.assertEqual(db.execute("PRAGMA integrity_check").fetchone()[0], "ok")

if __name__ == "__main__":
    unittest.main(verbosity=2)
