using BloomCare.Data;
using BloomCare.Repositories;
namespace BloomCare.Pages.AuditLogs;
public sealed class IndexModel(AuditLogRepository repo):AppPageModel{
    public List<Row> Rows {get;set;}=[];
    public void OnGet()=>Rows=repo.List();
}
