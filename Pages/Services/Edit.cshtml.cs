using BloomCare.Repositories;
using BloomCare.Models;
using Microsoft.AspNetCore.Mvc;
namespace BloomCare.Pages.Services;
public sealed class EditModel(ServiceRepository repository):AppPageModel {
    [BindProperty] public long Id {get;set;}
    [BindProperty] public string Name {get;set;}="";
    [BindProperty] public string Category {get;set;}="";
    [BindProperty] public int Duration {get;set;}=60;
    [BindProperty] public decimal Price {get;set;}
    [BindProperty] public bool Active {get;set;}=true;
    public IActionResult OnGet(long id=0) {
        Id=id;if(id==0)return Page();var r=repository.Get(id);if(r==null)return NotFound();
        Name=r.Str("name");Category=r.Str("category");Duration=(int)r.Num("duration");Price=r.Num("price")/100m;Active=r.Bool("active");return Page();
    }
    public IActionResult OnPost()=>Safe(()=>{repository.Save(Actor,Id,new BloomCare.Models.Service(Name??"",Category??"",Duration,Price,Active));Notice();return RedirectToPage("Index");});
}
