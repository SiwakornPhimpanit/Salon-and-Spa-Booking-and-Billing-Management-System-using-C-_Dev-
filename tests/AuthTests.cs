using BloomCare.Helpers;
using BloomCare.Repositories;
using BloomCare.Services;
using Xunit;
namespace BloomCare.Tests;
public sealed class AuthTests {
    [Fact] public void HashRoundTrip(){
        string hash=PasswordHelper.Hash("ExamplePassword!");
        Assert.True(PasswordHelper.Verify("ExamplePassword!",hash));Assert.False(PasswordHelper.Verify("wrong",hash));
    }
    [Fact] public void RejectInvalidAndInactiveAccounts(){
        using var t=new TestDatabase();var repo=new UserRepository(t.Db);var auth=new AuthService(repo,new AuditService(t.Db));
        Assert.Null(auth.Login("desk","wrong"));Assert.NotNull(auth.Login("desk","DemoDesk!2026"));
        repo.Save(1,2,new BloomCare.Models.User("desk","Receptionist","RECEPTIONIST",false),null);
        Assert.Null(auth.Login("desk","DemoDesk!2026"));
    }
}
