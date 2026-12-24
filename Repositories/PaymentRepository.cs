using BloomCare.Data;
namespace BloomCare.Repositories;
public sealed class PaymentRepository(Database db) {
    const string Select="SELECT p.*,i.number AS invoice,i.total,i.amount_paid,c.full_name AS customer,sv.name AS service,u.username AS cashier FROM payments p JOIN invoices i ON p.invoice_id=i.id JOIN customers c ON i.customer_id=c.id JOIN appointments a ON i.appointment_id=a.id JOIN services sv ON a.service_id=sv.id JOIN users u ON p.created_by=u.id";
    public Row? Get(long id)=>db.Read(s=>s.One(Select+" WHERE p.id=@id",("@id",id)));
    public List<Row> List(long invoiceId=0)=>db.Read(s=>s.Query(Select+" WHERE (@id=0 OR p.invoice_id=@id) ORDER BY p.id DESC",("@id",invoiceId)));
}
