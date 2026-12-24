using BloomCare.Data;
namespace BloomCare.Repositories;
public sealed class InvoiceRepository(Database db) {
    const string Select="SELECT i.*,c.full_name AS customer,a.code AS appointment,sv.name AS service FROM invoices i JOIN customers c ON i.customer_id=c.id JOIN appointments a ON i.appointment_id=a.id JOIN services sv ON a.service_id=sv.id";
    public Row? Get(long id)=>db.Read(s=>s.One(Select+" WHERE i.id=@id",("@id",id)));
    public List<Row> List(string status="",string q="")=>db.Read(s=>s.Query(Select+" WHERE (@s='' OR i.status=@s) AND (i.number LIKE @q OR c.full_name LIKE @q) ORDER BY i.id DESC",("@s",status),("@q","%"+q+"%")));
}
