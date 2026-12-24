# BloomCare — Salon & Spa Management

เว็บแอปพลิเคชันจัดการร้านเสริมสวยและสปา (ต้นแบบเพื่อการศึกษา) ด้วย C# 12, ASP.NET Core 8 Razor Pages และ SQLite

## Features
- Dashboard, ลูกค้า, บริการ, พนักงาน, จองคิว / แก้ไข / Check-in / ยกเลิก / No-show
- ป้องกันคิวซ้ำและเวลาสิ้นสุดเกินเวลาปิดร้าน; ออกใบแจ้งหนี้ครั้งเดียวเมื่อเสร็จบริการ
- ชำระเงินบางส่วน / เต็มจำนวน, อ้างอิง PromptPay/บัตร/โอนเงิน, พิมพ์ใบเสร็จภายใน
- ผู้ดูแลระบบให้ส่วนลด ยกเลิกรายการ และจัดการผู้ใช้; ประวัติรายการ, รายงาน CSV
- PBKDF2, Cookie Authentication, antiforgery, query parameters และ transactions

## Install and run (Windows)
1. ติดตั้ง [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (SDK ไม่ใช่ Runtime อย่างเดียว)
2. แตก ZIP แล้วเปิด PowerShell ในโฟลเดอร์นี้
3. ใช้คำสั่ง

```powershell
dotnet --version
dotnet restore BloomCare.sln
dotnet build BloomCare.sln
.\run.bat
```

เปิด http://localhost:5080 (หรือเปิด BloomCare.sln ใน Visual Studio แล้วกด F5 โดยเลือก BloomCare เป็น Startup Project)
Linux/macOS: `./run.sh`

### Demo login (Development only; ฐานข้อมูลใหม่)
| Username | Password | Role |
|---|---|---|
| admin | DemoAdmin!2026 | ADMIN |
| desk | DemoDesk!2026 | RECEPTIONIST |

ระบบสร้างฐานข้อมูลและข้อมูลสมมติครั้งแรกโดยอัตโนมัติ บัญชีตัวอย่างใช้สำหรับทดสอบในเครื่องเท่านั้น ห้ามเผยแพร่โหมด Development สู่สาธารณะ

### Workflow
เพิ่มลูกค้า พนักงาน และบริการ → จองวันในอนาคต/ช่วงเวลาที่ยังไม่ผ่าน → Check-in ในวันนัดหมาย → เสร็จสิ้น → รับชำระเงิน → พิมพ์ใบเสร็จ

## Tests
```powershell
dotnet test BloomCare.sln
```
ชุดทดสอบ xUnit ใช้ฐานข้อมูลชั่วคราว ครอบคลุมคิวซ้ำ เวลาไม่ถูกต้อง สร้างใบแจ้งหนี้ซ้ำ ส่วนลด สิทธิ์ ชำระเงินเกิน และยกเลิกการชำระเงิน
**สถานะการตรวจสอบของ ZIP นี้:** ทดสอบ SQLite schema 5 กรณีผ่าน ตรวจสอบโครงสร้างไฟล์และ JavaScript แล้ว ไม่ได้รัน dotnet build/test เนื่องจากสภาพแวดล้อมที่สร้างไฟล์ไม่มี .NET SDK

## Docker (local demo)
```bash
docker build -t bloomcare .
docker run --rm -p 127.0.0.1:5080:8080 -e ASPNETCORE_ENVIRONMENT=Development -v bloomcare-dev:/app/Database bloomcare
```
เปิด http://localhost:5080

## Production notes
- ใช้ ASPNETCORE_ENVIRONMENT=Production และฐานข้อมูลใหม่ (ห้ามนำฐานข้อมูล demo ไปใช้งานจริง)
- ตั้ง BLOOMCARE_ADMIN_PASSWORD เป็นรหัสผ่านเฉพาะที่ยาวอย่างน้อย 12 ตัวอักษรก่อน startup ครั้งแรก
- ตั้ง BLOOMCARE_DB ให้เป็น path ภายใน persistent disk ซึ่ง process เขียนได้
- ระบบใช้ Secure cookie ใน Production จึงต้องเข้าผ่าน HTTPS; จัด TLS ด้วย reverse proxy/hosting และกำหนด Data Protection key persistence ตามสภาพแวดล้อมก่อนใช้งานจริง
- จำกัดระบบให้ใช้งานโดยพนักงานที่ได้รับอนุญาต, backup ฐานข้อมูล, ตั้ง rate limiting/lockout สำหรับ login ผ่านระบบจริง และตรวจสอบ security, privacy และ load test ก่อน production
- PromptPay/บัตร/โอนเงินเป็นการบันทึกหลักฐานด้วยมือ ไม่ใช่ payment gateway; ใบเสร็จเป็นเอกสารภายใน ไม่ใช่ใบกำกับภาษี
- เวลาร้านใช้ประเทศไทย UTC+7; database timestamps เป็น UTC; เงินเก็บเป็นจำนวนเต็มสตางค์ (CSV ระบุหน่วย)
- โปรเจกต์ SQLite เป็นการติดตั้งแบบ instance เดียว; ไม่แนะนำ network filesystem หรือหลาย replica เขียนไฟล์ร่วมกัน
- ไม่มีการลบธุรกรรม: ใช้การ Void พร้อมเหตุผล ส่วนข้อมูลลูกค้า/พนักงาน/บริการใช้ Active/Inactive

## Architecture
Pages → Services / Repositories → Data → SQLite. ดู docs/architecture.md และ docs/database.md

## License
MIT (original educational starter source). ไม่มี source code หรือภาพจากแอปต้นฉบับที่นำมาอ้างอิง
