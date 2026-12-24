using BloomCare.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
namespace BloomCare.Pages;
public sealed class LoginModel(AuthService auth) : AppPageModel {
    [BindProperty] public string Username {get;set;}="";
    [BindProperty] public string Password {get;set;}="";
    public IActionResult OnGet()=>User.Identity?.IsAuthenticated==true?RedirectToPage("/Index"):Page();
    public async Task<IActionResult> OnPostAsync() {
        var principal=auth.Login(Username??"",Password??"");
        if(principal==null){ModelState.AddModelError("","ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง");return Page();}
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,principal);
        return RedirectToPage("/Index");
    }
}
