using BloomCare.Helpers;
using BloomCare.Models;
using BloomCare.Services;
using Xunit;
namespace BloomCare.Tests;
public sealed class BookingTests {
    [Fact] public void OverlapRejectedAndAdjacentAllowed(){
        using var t=new TestDatabase();var booking=new BookingService(t.Db);
        var input=new Appointment(1,1,1,TestDatabase.Tomorrow,"09:00","");
        var id=booking.Save(1,0,input);
        Assert.Throws<RuleException>(()=>booking.Save(1,0,input with {StartTime="09:15"}));
        Assert.True(booking.Save(1,0,input with {StartTime="09:45"})>0);
        booking.ChangeStatus(1,id,"CANCELLED");
        Assert.True(booking.Save(1,0,input)>0);
    }
    [Theory] [InlineData("08:30")] [InlineData("09:10")] [InlineData("19:00")]
    public void InvalidTimesRejected(string time){
        using var t=new TestDatabase();var booking=new BookingService(t.Db);
        Assert.Throws<RuleException>(()=>booking.Save(1,0,new Appointment(1,3,1,TestDatabase.Tomorrow,time,"")));
    }
}
