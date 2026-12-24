# SQLite
| Table | Relationships |
|---|---|
| users | user_id for audit, creator of appointments/payments |
| customers | customer_id on appointments and invoices |
| services | service_id on appointments |
| staff | staff_id on appointments |
| appointments | links customers, staff, services; unique code |
| invoices | unique appointment_id and invoice number |
| payments | invoice_id, unique receipt number |
| audit_logs | optional user_id, entity and entity_id |
Amounts are integer satang. Appointment date/time are Thailand local; event timestamps are UTC.
Foreign keys and CHECK/UNIQUE constraints enabled. Conflicts and balance checks run inside write transactions.
Schema is embedded in application. The database shipped in the ZIP contains only empty tables.
