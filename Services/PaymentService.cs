using BloomCare.Data;
using BloomCare.Models;
using BloomCare.Helpers;
using BloomCare.Repositories;
using static BloomCare.Helpers.ValidationHelper;
namespace BloomCare.Services;
public sealed class PaymentService(Database db) {
    public long Post(long actor,Payment payment)=>db.Write(s=>{
        var i=BillingService.Invoice(s,payment.InvoiceId); var amount=Satang(payment.Amount);
        Require(i.Str("status") is "UNPAID" or "PARTIAL","ไม่สามารถรับเงินในสถานะนี้");
        Require(amount>0 && amount<=i.Num("total")-i.Num("amount_paid"),"ยอดชำระต้องมากกว่า 0 และไม่เกินยอดคงเหลือ");
        Require(new[]{"CASH","PROMPTPAY","CARD","BANK"}.Contains(payment.Method),"ช่องทางชำระไม่ถูกต้อง");
        var reference=Optional(payment.Reference,150);
        Require(payment.Method=="CASH"||reference.Length>=4,"กรุณาระบุเลขอ้างอิงอย่างน้อย 4 ตัวอักษร");
        s.Exec("INSERT INTO payments(receipt_number,invoice_id,amount,method,reference,created_by) VALUES (@n,@i,@a,@m,@r,@u)",("@n",CodeGenerator.Next(s,"payments",$"RCPT-{ThaiNow.Year}-")),("@i",payment.InvoiceId),("@a",amount),("@m",payment.Method),("@r",reference),("@u",actor));
        long id=s.LastId(); BillingService.Recalculate(s,payment.InvoiceId);
        AuditLogRepository.Add(s,actor,"POST","payments",id);return id;
    });
    public long Void(long actor,long id,string reason)=>db.Write(s=>{
        BillingService.Admin(s,actor); reason=Required(reason,"เหตุผล",500);
        var p=s.One("SELECT * FROM payments WHERE id=@id",("@id",id))??throw new RuleException("ไม่พบการชำระเงิน");
        Require(p.Str("status")=="POSTED","รายการถูกยกเลิกแล้ว");
        s.Exec("UPDATE payments SET status='VOID',void_reason=@r,void_by=@u,void_at=CURRENT_TIMESTAMP WHERE id=@id",("@r",reason),("@u",actor),("@id",id));
        BillingService.Recalculate(s,p.Num("invoice_id"));AuditLogRepository.Add(s,actor,"VOID","payments",id,reason);
        return p.Num("invoice_id");
    });
}
