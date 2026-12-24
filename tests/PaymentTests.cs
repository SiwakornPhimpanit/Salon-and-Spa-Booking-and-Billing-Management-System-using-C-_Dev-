using BloomCare.Helpers;
using BloomCare.Models;
using BloomCare.Services;
using Xunit;
namespace BloomCare.Tests;
public sealed class PaymentTests {
    [Fact] public void PartialPaymentOverpaymentAndVoid(){
        using var t=new TestDatabase();var billing=new BillingService(t.Db);var pay=new PaymentService(t.Db);long id=billing.Complete(1,t.CheckedIn());
        long p=pay.Post(2,new Payment(id,100,"CASH",""));
        Assert.Equal("PARTIAL",t.Db.Read(s=>s.One("SELECT status FROM invoices")!.Str("status")));
        Assert.Throws<RuleException>(()=>pay.Post(2,new Payment(id,251,"CASH","")));
        Assert.Throws<RuleException>(()=>pay.Post(2,new Payment(id,100,"PROMPTPAY","")));
        Assert.Throws<RuleException>(()=>billing.Void(1,id,"correction"));
        long p2=pay.Post(2,new Payment(id,250,"PROMPTPAY","1234"));
        Assert.Equal("PAID",t.Db.Read(s=>s.One("SELECT status FROM invoices")!.Str("status")));
        Assert.Throws<RuleException>(()=>pay.Void(2,p,"not permitted"));
        pay.Void(1,p2,"correction");pay.Void(1,p,"correction");billing.Void(1,id,"correction");
        Assert.Equal("VOID",t.Db.Read(s=>s.One("SELECT status FROM invoices")!.Str("status")));
    }
}
