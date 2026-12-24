using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BloomCare.Helpers;
using Microsoft.Data.Sqlite;
namespace BloomCare.Pages;
public abstract class AppPageModel : PageModel {
    public long Actor => long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id)?id:0;
    public bool IsAdmin=>User.IsInRole("ADMIN");
    public string Money(long satang)=>ValidationHelper.Money(satang);
    public void Notice(string message="บันทึกสำเร็จ")=>TempData["Notice"]=message;
    protected IActionResult Safe(Func<IActionResult> action,Action? reload=null) {
        try {
            if(!ModelState.IsValid) throw new RuleException("กรุณาตรวจสอบข้อมูลที่กรอก");
            return action();
        } catch(RuleException e){ModelState.AddModelError("",e.Message);}
          catch(SqliteException e) when(e.SqliteErrorCode==19){ModelState.AddModelError("","ข้อมูลซ้ำหรือไม่ตรงตามเงื่อนไขฐานข้อมูล");}
          catch(SqliteException e) when(e.SqliteErrorCode==5||e.SqliteErrorCode==6){ModelState.AddModelError("","ฐานข้อมูลกำลังถูกใช้งาน กรุณาลองใหม่");}
        reload?.Invoke();return Page();
    }
}
