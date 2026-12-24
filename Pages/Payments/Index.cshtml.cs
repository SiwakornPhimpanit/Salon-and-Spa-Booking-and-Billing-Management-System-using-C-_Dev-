using BloomCare.Data;
using BloomCare.Repositories;
namespace BloomCare.Pages.Payments;
public sealed class IndexModel(PaymentRepository repo):AppPageModel {
    public List<Row> Rows {get;set;}=[];
    public void OnGet()=>Rows=repo.List();
}
