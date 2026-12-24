using BloomCare.Helpers;
using BloomCare.Services;
using Xunit;
namespace BloomCare.Tests;
public sealed class BillingTests {
    [Fact] public void CompleteCreatesExactlyOneInvoice(){
        using var t=new TestDatabase();var bill=new BillingService(t.Db);long appointment=t.CheckedIn();
        long id=bill.Complete(1,appointment);
        Assert.True(id>0);Assert.Throws<RuleException>(()=>bill.Complete(1,appointment));
        Assert.Equal(1L,t.Db.Read(s=>s.Scalar("SELECT COUNT(*) FROM invoices")));
    }
    [Fact] public void OnlyAdministratorMayDiscount(){
        using var t=new TestDatabase();var bill=new BillingService(t.Db);long id=bill.Complete(1,t.CheckedIn());
        Assert.Throws<RuleException>(()=>bill.Discount(2,id,10));bill.Discount(1,id,50);
        Assert.Equal(30000L,t.Db.Read(s=>s.Scalar("SELECT total FROM invoices WHERE id=@id",("@id",id))));
    }
}
