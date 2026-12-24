using BloomCare.Data;
using BloomCare.Repositories;
using BloomCare.Services;
using BloomCare.Helpers;
namespace BloomCare.Pages;
public sealed class IndexModel(ReportService reports,AppointmentRepository appointments,PaymentRepository payments):AppPageModel {
    public Row Stats {get;set;}=new();
    public List<Row> Schedule {get;set;}=[];
    public List<Row> Recent {get;set;}=[];
    public List<Row> Top {get;set;}=[];
    public void OnGet(){
        Stats=reports.Dashboard();Schedule=appointments.List(ValidationHelper.Today).OrderBy(r=>r.Str("start_time")).ToList();Recent=payments.List().Take(5).ToList();
        Top=reports.TopServices(ValidationHelper.ThaiNow.AddDays(-30).ToString("yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture),ValidationHelper.Today);
    }
}
