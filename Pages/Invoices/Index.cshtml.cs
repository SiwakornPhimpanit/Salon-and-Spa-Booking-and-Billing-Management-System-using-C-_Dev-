using BloomCare.Data;
using BloomCare.Repositories;
using Microsoft.AspNetCore.Mvc;
namespace BloomCare.Pages.Invoices;
public sealed class IndexModel(InvoiceRepository repo):AppPageModel {
    [BindProperty(SupportsGet=true)] public string Status {get;set;}="";
    [BindProperty(SupportsGet=true)] public string Q {get;set;}="";
    public List<Row> Rows {get;set;}=[];
    public void OnGet()=>Rows=repo.List(Status??"",Q??"");
}
