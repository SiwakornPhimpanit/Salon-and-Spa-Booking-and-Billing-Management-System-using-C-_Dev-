using BloomCare.Data;
using BloomCare.Helpers;
using BloomCare.Services;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text;
namespace BloomCare.Pages.Reports;
public sealed class IndexModel(ReportService reports):AppPageModel {
    [BindProperty(SupportsGet=true)] public string From {get;set;}=ValidationHelper.ThaiNow.ToString("yyyy-MM-01",CultureInfo.InvariantCulture);
    [BindProperty(SupportsGet=true)] public string To {get;set;}=ValidationHelper.Today;
    public List<Row> Daily {get;set;}=[];
    public List<Row> Methods {get;set;}=[];
    public List<Row> Top {get;set;}=[];
    public List<Row> Workload {get;set;}=[];
    public List<Row> Statuses {get;set;}=[];
    public IActionResult OnGet()=>Safe(()=>{
        ReportService.ValidateRange(From??"",To??"");Daily=reports.Collections(From!,To!);Methods=reports.Methods(From!,To!);Top=reports.TopServices(From!,To!);Workload=reports.StaffWorkload(From!,To!);Statuses=reports.Statuses(From!,To!);return Page();
    });
    static string Csv(string value) {
        if(value.Length>0 && ("=+-@\t\r".Contains(value[0])||value.StartsWith("\n")))value="'"+value;
        return "\""+value.Replace("\"","\"\"")+"\"";
    }
    public IActionResult OnGetExport(string kind)=>Safe(()=>{
        ReportService.ValidateRange(From??"",To??"");var rows=reports.Export(kind,From!,To!);
        string[] columns=kind switch {
            "payments"=>["receipt_number","invoice_id","amount_satang","method","reference","status","paid_at"],
            "invoices"=>["number","customer_id","subtotal_satang","discount_satang","total_satang","amount_paid_satang","status","created_at"],
            "appointments"=>["code","customer_id","service_id","staff_id","date","start_time","end_time","status"],
            "outstanding"=>["number","customer_id","total_satang","amount_paid_satang","balance_satang","status"],
            _=>throw new RuleException("รายงานไม่ถูกต้อง")
        };
        var sb=new StringBuilder();sb.AppendLine(string.Join(",",columns));
        foreach(var row in rows)sb.AppendLine(string.Join(",",columns.Select(c=>Csv(row.Str(c.EndsWith("_satang")?c[..^7]:c)))));
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray(),"text/csv; charset=utf-8",kind+"-"+From+"-"+To+".csv");
    });
}
