using BloomCare.Repositories;
using Microsoft.AspNetCore.Mvc;
namespace BloomCare.Pages.Users;
public sealed class EditModel(UserRepository repo):AppPageModel {
    [BindProperty] public long Id {get;set;}
    [BindProperty] public string Username {get;set;}="";
    [BindProperty] public string FullName {get;set;}="";
    [BindProperty] public string Role {get;set;}="RECEPTIONIST";
    [BindProperty] public bool Active {get;set;}=true;
    [BindProperty] public string? Password {get;set;}
    public IActionResult OnGet(long id=0){Id=id;if(id==0)return Page();var r=repo.Get(id);if(r==null)return NotFound();Username=r.Str("username");FullName=r.Str("full_name");Role=r.Str("role");Active=r.Bool("active");return Page();}
    public IActionResult OnPost(){if(!IsAdmin)return Forbid();return Safe(()=>{repo.Save(Actor,Id,new BloomCare.Models.User(Username??"",FullName??"",Role??"",Active),Password);Notice();return RedirectToPage("Index");});}
}
