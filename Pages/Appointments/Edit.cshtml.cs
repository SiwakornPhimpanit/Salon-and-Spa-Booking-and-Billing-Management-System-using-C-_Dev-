using BloomCare.Repositories;
using BloomCare.Services;
using Microsoft.AspNetCore.Mvc;
namespace BloomCare.Pages.Appointments;
public sealed class EditModel(BookingService booking,CustomerRepository customers,ServiceRepository services,StaffRepository staff,AppointmentRepository repo):BookingPageModel(booking,customers,services,staff) {
    public IActionResult OnGet(long id){
        var r=repo.Get(id);if(r==null)return NotFound();if(r.Str("status")!="SCHEDULED")return RedirectToPage("Details",new{id});
        Id=id;CustomerId=r.Num("customer_id");ServiceId=r.Num("service_id");StaffId=r.Num("staff_id");Date=r.Str("date");StartTime=r.Str("start_time");Notes=r.Str("notes");Load();return Page();
    }
    public IActionResult OnPost()=>Save(Id);
}
