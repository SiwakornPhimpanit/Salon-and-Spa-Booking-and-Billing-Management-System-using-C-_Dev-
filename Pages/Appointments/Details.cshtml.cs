using BloomCare.Data;
using BloomCare.Repositories;
using BloomCare.Services;
using Microsoft.AspNetCore.Mvc;
namespace BloomCare.Pages.Appointments;
public sealed class DetailsModel(AppointmentRepository repo,InvoiceRepository invoices,BookingService booking,BillingService billing):AppPageModel {
    public Row Item {get;set;}=new();
    public long InvoiceId {get;set;}
    [BindProperty] public long Id {get;set;}
    void Load(){Item=repo.Get(Id)??new();InvoiceId=invoices.List().FirstOrDefault(x=>x.Num("appointment_id")==Id)?.Num("id")??0;}
    public IActionResult OnGet(long id){Id=id;Load();return Item.Count==0?NotFound():Page();}
    public IActionResult OnPostStatus(string target)=>Safe(()=>{booking.ChangeStatus(Actor,Id,target??"");Notice("อัปเดตสถานะสำเร็จ");return RedirectToPage(new{id=Id});},Load);
    public IActionResult OnPostComplete()=>Safe(()=>{var id=billing.Complete(Actor,Id);Notice("สร้างใบแจ้งหนี้แล้ว");return RedirectToPage("/Invoices/Details",new{id});},Load);
}
