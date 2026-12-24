using BloomCare.Data;
using BloomCare.Helpers;
using System.Globalization;
using static BloomCare.Helpers.ValidationHelper;
namespace BloomCare.Services;
public sealed class ReportService(Database db) {
    public Row Dashboard()=>db.Read(s=>s.One(@"SELECT
      (SELECT COUNT(*) FROM appointments WHERE date=@d AND status NOT IN ('CANCELLED','NO_SHOW')) AS bookings,
      (SELECT COUNT(*) FROM appointments WHERE date=@d AND status='CHECKED_IN') AS checked_in,
      (SELECT COALESCE(SUM(amount),0) FROM payments WHERE status='POSTED' AND date(paid_at,'+7 hours')=@d) AS collected,
      (SELECT COALESCE(SUM(total-amount_paid),0) FROM invoices WHERE status IN ('UNPAID','PARTIAL')) AS outstanding",("@d",Today))!);
    public static void ValidateRange(string from,string to) {
        Require(DateOnly.TryParseExact(from,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var a)
        && DateOnly.TryParseExact(to,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var b) && a<=b,"ช่วงวันที่ไม่ถูกต้อง");
    }
    public List<Row> Collections(string from,string to)=>db.Read(s=>s.Query("SELECT date(paid_at,'+7 hours') AS date,COUNT(*) AS count,SUM(amount) AS total FROM payments WHERE status='POSTED' AND date(paid_at,'+7 hours') BETWEEN @f AND @t GROUP BY date ORDER BY date",("@f",from),("@t",to)));
    public List<Row> Methods(string from,string to)=>db.Read(s=>s.Query("SELECT method,COUNT(*) AS count,SUM(amount) AS total FROM payments WHERE status='POSTED' AND date(paid_at,'+7 hours') BETWEEN @f AND @t GROUP BY method ORDER BY total DESC",("@f",from),("@t",to)));
    public List<Row> TopServices(string from,string to)=>db.Read(s=>s.Query("SELECT sv.name,COUNT(*) AS count FROM appointments a JOIN services sv ON a.service_id=sv.id WHERE a.date BETWEEN @f AND @t AND a.status='COMPLETED' GROUP BY sv.id ORDER BY count DESC",("@f",from),("@t",to)));
    public List<Row> StaffWorkload(string from,string to)=>db.Read(s=>s.Query("SELECT st.full_name AS name,COUNT(*) AS count FROM appointments a JOIN staff st ON a.staff_id=st.id WHERE a.date BETWEEN @f AND @t AND a.status NOT IN ('CANCELLED','NO_SHOW') GROUP BY st.id ORDER BY count DESC",("@f",from),("@t",to)));
    public List<Row> Statuses(string from,string to)=>db.Read(s=>s.Query("SELECT status,COUNT(*) AS count FROM appointments WHERE date BETWEEN @f AND @t GROUP BY status",("@f",from),("@t",to)));
    public List<Row> Export(string kind,string from,string to)=>db.Read(s=>kind switch {
        "payments"=>s.Query("SELECT receipt_number,invoice_id,amount,method,reference,status,paid_at FROM payments WHERE date(paid_at,'+7 hours') BETWEEN @f AND @t ORDER BY id",("@f",from),("@t",to)),
        "invoices"=>s.Query("SELECT number,customer_id,subtotal,discount,total,amount_paid,status,created_at FROM invoices WHERE date(created_at,'+7 hours') BETWEEN @f AND @t ORDER BY id",("@f",from),("@t",to)),
        "appointments"=>s.Query("SELECT code,customer_id,service_id,staff_id,date,start_time,end_time,status FROM appointments WHERE date BETWEEN @f AND @t ORDER BY id",("@f",from),("@t",to)),
        "outstanding"=>s.Query("SELECT number,customer_id,total,amount_paid,total-amount_paid AS balance,status FROM invoices WHERE status IN ('UNPAID','PARTIAL') ORDER BY id"),
        _=>throw new RuleException("รายงานไม่ถูกต้อง")
    });
}
