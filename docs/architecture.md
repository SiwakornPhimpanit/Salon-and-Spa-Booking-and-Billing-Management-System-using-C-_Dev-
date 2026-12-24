# Architecture
- Presentation: Razor Pages, page models, shared sidebar/layout, server-rendered views, CSS/JS.
- Application: BookingService, BillingService, PaymentService, AuthService, ReportService, AuditService.
- Repositories: parameterized CRUD and queries.
- Data: SQLite connections, immediate write transactions, schema and development seed.
- Auth: signed cookie, role policies, per-request active & security-stamp check.
- Business hours: 09:00–20:00, start 09:00–19:00 in 15-minute intervals, end <= 20:00.
- Payment amounts use integer satang; duplicate invoice prevented with UNIQUE appointment_id.
- No automatic external payment acceptance, tax integration or online customer booking.
