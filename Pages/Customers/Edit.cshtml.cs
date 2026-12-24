using BloomCare.Repositories;
using BloomCare.Models;
using Microsoft.AspNetCore.Mvc;
namespace BloomCare.Pages.Customers;
public sealed class EditModel(CustomerRepository repository):AppPageModel {
    [BindProperty] public long Id {get;set;}
    [BindProperty] public string FullName {get;set;}="";
    [BindProperty] public string Phone {get;set;}="";
    [BindProperty] public string Email {get;set;}="";
    [BindProperty] public string Notes {get;set;}="";
    [BindProperty] public bool Active {get;set;}=true;
    public IActionResult OnGet(long id=0) {
        Id=id;if(id==0)return Page();var r=repository.Get(id);if(r==null)return NotFound();
        FullName=r.Str("full_name");Phone=r.Str("phone");Email=r.Str("email");Notes=r.Str("notes");Active=r.Bool("active");return Page();
    }
    public IActionResult OnPost()=>Safe(()=>{repository.Save(Actor,Id,new BloomCare.Models.Customer(FullName??"",Phone??"",Email??"",Notes??"",Active));Notice();return RedirectToPage("Index");});
}
