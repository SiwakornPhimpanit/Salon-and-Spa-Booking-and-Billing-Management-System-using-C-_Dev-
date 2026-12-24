using BloomCare.Data;
using BloomCare.Repositories;
using Microsoft.AspNetCore.Mvc;
namespace BloomCare.Pages.Customers;
public sealed class IndexModel(CustomerRepository repository):AppPageModel {
    [BindProperty(SupportsGet=true)] public string Q {get;set;}="";
    [BindProperty(SupportsGet=true)] public bool OnlyActive {get;set;}
    public List<Row> Rows {get;set;}=[];
    public void OnGet()=>Rows=repository.List(Q??"",OnlyActive);
}
