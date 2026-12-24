using BloomCare.Data;
using BloomCare.Repositories;
namespace BloomCare.Pages.Users;
public sealed class IndexModel(UserRepository repo):AppPageModel{
    public List<Row> Rows {get;set;}=[];
    public void OnGet()=>Rows=repo.List();
}
