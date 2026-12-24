using BloomCare.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
namespace BloomCare.Pages;
public sealed class LogoutModel(AuditService audit):AppPageModel {
    public IActionResult OnGet()=>RedirectToPage("/Index");
    public async Task<IActionResult> OnPostAsync(){
        audit.Record(Actor,"LOGOUT","users",Actor);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);return RedirectToPage("/Login");
    }
}
