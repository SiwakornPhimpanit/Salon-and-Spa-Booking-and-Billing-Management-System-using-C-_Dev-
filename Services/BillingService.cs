using BloomCare.Data;
using BloomCare.Helpers;
using BloomCare.Repositories;
using static BloomCare.Helpers.ValidationHelper;
namespace BloomCare.Services;
public sealed class BillingService(Database db) {
    public long Complete(long actor,long appointmentId)=>db.Write(s=>{
        var a=s.One("SELECT * FROM appointments WHERE id=@id",("@id",appointmentId))??throw new RuleException("ไม่พบการจอง");
        Require(a.Str("status")=="CHECKED_IN","ต้อง Check-in ก่อนเสร็จสิ้นบริการ");
        long price=a.Num("price");
        s.Exec("UPDATE appointments SET status='COMPLETED' WHERE id=@id",("@id",appointmentId));
        s.Exec("INSERT INTO invoices(number,appointment_id,customer_id,subtotal,total,status) VALUES (@n,@a,@c,@p,@p,@st)",("@n",CodeGenerator.Next(s,"invoices",$"INV-{ThaiNow.Year}-")),("@a",appointmentId),("@c",a.Num("customer_id")),("@p",price),("@st",price==0?"PAID":"UNPAID"));
        long id=s.LastId();
        AuditLogRepository.Add(s,actor,"COMPLETE","appointments",appointmentId);
        AuditLogRepository.Add(s,actor,"CREATE","invoices",id);
        return id;
    });
    internal static void Admin(DbSession s,long actor)=>Require(s.Scalar("SELECT COUNT(*) FROM users WHERE id=@id AND role='ADMIN' AND active=1",("@id",actor))==1,"ต้องเป็นผู้ดูแลระบบ");
    internal static Row Invoice(DbSession s,long id)=>s.One("SELECT * FROM invoices WHERE id=@id",("@id",id))??throw new RuleException("ไม่พบใบแจ้งหนี้");
    public void Discount(long actor,long id,decimal amount)=>db.Write(s=>{
        Admin(s,actor); var i=Invoice(s,id); var discount=Satang(amount);
        Require(i.Str("status")=="UNPAID" && i.Num("amount_paid")==0,"ให้ส่วนลดได้ก่อนชำระเงินเท่านั้น");
        Require(discount<=i.Num("subtotal"),"ส่วนลดเกินยอด");
        var total=i.Num("subtotal")-discount;
        s.Exec("UPDATE invoices SET discount=@d,total=@t,status=@s WHERE id=@id",("@d",discount),("@t",total),("@s",total==0?"PAID":"UNPAID"),("@id",id));
        AuditLogRepository.Add(s,actor,"DISCOUNT","invoices",id,$"discount satang={discount}");return 0;
    });
    public void Void(long actor,long id,string reason)=>db.Write(s=>{
        Admin(s,actor); var i=Invoice(s,id); reason=Required(reason,"เหตุผล",500);
        Require(i.Str("status")!="VOID","รายการถูกยกเลิกแล้ว");
        Require(s.Scalar("SELECT COUNT(*) FROM payments WHERE invoice_id=@id AND status='POSTED'",("@id",id))==0,"กรุณายกเลิกการรับเงินก่อน");
        s.Exec("UPDATE invoices SET status='VOID',void_reason=@r WHERE id=@id",("@r",reason),("@id",id));
        AuditLogRepository.Add(s,actor,"VOID","invoices",id,reason);return 0;
    });
    internal static void Recalculate(DbSession s,long id) {
        var i=Invoice(s,id); Require(i.Str("status")!="VOID","ใบแจ้งหนี้ถูกยกเลิก");
        var paid=s.Scalar("SELECT COALESCE(SUM(amount),0) FROM payments WHERE invoice_id=@id AND status='POSTED'",("@id",id));
        var status=paid==i.Num("total")?"PAID":paid==0?"UNPAID":"PARTIAL";
        s.Exec("UPDATE invoices SET amount_paid=@p,status=@s WHERE id=@id",("@p",paid),("@s",status),("@id",id));
    }
}
