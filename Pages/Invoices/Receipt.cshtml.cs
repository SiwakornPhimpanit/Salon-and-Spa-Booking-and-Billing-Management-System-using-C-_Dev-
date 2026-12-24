using BloomCare.Data;
using BloomCare.Repositories;
using Microsoft.AspNetCore.Mvc;
namespace BloomCare.Pages.Invoices;
public sealed class ReceiptModel(PaymentRepository repo):AppPageModel {
    public Row Item {get;set;}=new();
    public IActionResult OnGet(long id){Item=repo.Get(id)??new();return Item.Count==0?NotFound():Page();}
}
