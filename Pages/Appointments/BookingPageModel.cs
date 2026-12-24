using BloomCare.Data;
using BloomCare.Helpers;
using BloomCare.Models;
using BloomCare.Repositories;
using BloomCare.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace BloomCare.Pages.Appointments;
public abstract class BookingPageModel(BookingService booking,CustomerRepository customers,ServiceRepository services,StaffRepository staff):AppPageModel {
    [BindProperty] public long Id {get;set;}
    [BindProperty] public long CustomerId {get;set;}
    [BindProperty] public long ServiceId {get;set;}
    [BindProperty] public long StaffId {get;set;}
    [BindProperty] public string Date {get;set;}=ValidationHelper.Today;
    [BindProperty] public string StartTime {get;set;}="09:00";
    [BindProperty] public string Notes {get;set;}="";
    public List<SelectListItem> Customers {get;set;}=[];
    public List<SelectListItem> Services {get;set;}=[];
    public List<SelectListItem> Staff {get;set;}=[];
    public void Load(){
        Customers=customers.List(onlyActive:true).Select(r=>new SelectListItem(r.Str("full_name")+" · "+r.Str("phone"),r.Str("id"))).ToList();
        Services=services.List(onlyActive:true).Select(r=>new SelectListItem(r.Str("name")+" · "+r.Str("duration")+" นาที · ฿"+Money(r.Num("price")),r.Str("id"))).ToList();
        Staff=staff.List(onlyActive:true).Select(r=>new SelectListItem(r.Str("full_name"),r.Str("id"))).ToList();
    }
    protected IActionResult Save(long id)=>Safe(()=>{var saved=booking.Save(Actor,id,new Appointment(CustomerId,ServiceId,StaffId,Date??"",StartTime??"",Notes??""));Notice("บันทึกการจองสำเร็จ");return RedirectToPage("Details",new{id=saved});},Load);
}
