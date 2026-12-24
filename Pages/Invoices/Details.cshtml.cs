using BloomCare.Data;
using BloomCare.Models;
using BloomCare.Repositories;
using BloomCare.Services;
using Microsoft.AspNetCore.Mvc;
namespace BloomCare.Pages.Invoices;
public sealed class DetailsModel(InvoiceRepository invoices,PaymentRepository payments,BillingService billing,PaymentService payment):AppPageModel {
    [BindProperty] public long Id {get;set;}
    [BindProperty] public decimal Amount {get;set;}
    [BindProperty] public string Method {get;set;}="CASH";
    [BindProperty] public string Reference {get;set;}="";
    [BindProperty] public decimal Discount {get;set;}
    [BindProperty] public string Reason {get;set;}="";
    public Row Item {get;set;}=new();
    public List<Row> Payments {get;set;}=[];
    void Load(){Item=invoices.Get(Id)??new();Payments=Id>0?payments.List(Id):[];}
    public IActionResult OnGet(long id){Id=id;Load();return Item.Count==0?NotFound():Page();}
    public IActionResult OnPostPay()=>Safe(()=>{var id=payment.Post(Actor,new Payment(Id,Amount,Method??"",Reference??""));Notice("รับชำระเงินแล้ว");return RedirectToPage("Receipt",new{id});},Load);
    public IActionResult OnPostDiscount(){if(!IsAdmin)return Forbid();return Safe(()=>{billing.Discount(Actor,Id,Discount);Notice();return RedirectToPage(new{id=Id});},Load);}
    public IActionResult OnPostVoidInvoice(){if(!IsAdmin)return Forbid();return Safe(()=>{billing.Void(Actor,Id,Reason);Notice();return RedirectToPage(new{id=Id});},Load);}
    public IActionResult OnPostVoidPayment(long paymentId){if(!IsAdmin)return Forbid();return Safe(()=>{var id=payment.Void(Actor,paymentId,Reason);Notice();return RedirectToPage(new{id});},Load);}
}
