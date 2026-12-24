using BloomCare.Repositories;
using BloomCare.Helpers;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
namespace BloomCare.Services;
public sealed class AuthService(UserRepository users,AuditService audit) {
    static readonly string DummyHash=PasswordHelper.Hash("never-a-valid-login");
    public ClaimsPrincipal? Login(string username,string password) {
        if(username.Length>50||password.Length>200)return null;
        var u=users.Find(username.Trim());
        var valid=PasswordHelper.Verify(password,u?.Str("password_hash")??DummyHash);
        if(!valid||u==null||!u.Bool("active"))return null;
        audit.Record(u.Num("id"),"LOGIN","users",u.Num("id"));
        return new ClaimsPrincipal(new ClaimsIdentity(new[]{
            new Claim(ClaimTypes.NameIdentifier,u.Num("id").ToString()),
            new Claim(ClaimTypes.Name,u.Str("username")),
            new Claim(ClaimTypes.Role,u.Str("role")),
            new Claim("security_stamp",u.Str("security_stamp"))
        },CookieAuthenticationDefaults.AuthenticationScheme));
    }
}
