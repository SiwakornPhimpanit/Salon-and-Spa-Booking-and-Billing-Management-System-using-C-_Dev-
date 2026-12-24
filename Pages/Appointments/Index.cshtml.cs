using BloomCare.Data;
using BloomCare.Repositories;
using Microsoft.AspNetCore.Mvc;
namespace BloomCare.Pages.Appointments;
public sealed class IndexModel(AppointmentRepository repo):AppPageModel {
    [BindProperty(SupportsGet=true)] public string Date {get;set;}="";
    [BindProperty(SupportsGet=true)] public string Status {get;set;}="";
    [BindProperty(SupportsGet=true)] public string Q {get;set;}="";
    public List<Row> Rows {get;set;}=[];
    public void OnGet()=>Rows=repo.List(Date??"",Status??"",Q??"");
}
