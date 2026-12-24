using BloomCare.Repositories;
using BloomCare.Services;
using Microsoft.AspNetCore.Mvc;
namespace BloomCare.Pages.Appointments;
public sealed class CreateModel(BookingService booking,CustomerRepository customers,ServiceRepository services,StaffRepository staff):BookingPageModel(booking,customers,services,staff) {
    public void OnGet()=>Load();
    public IActionResult OnPost()=>Save(0);
}
