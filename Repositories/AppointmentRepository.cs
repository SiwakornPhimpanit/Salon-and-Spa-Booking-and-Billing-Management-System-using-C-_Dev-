using BloomCare.Data;
namespace BloomCare.Repositories;
public sealed class AppointmentRepository(Database db) {
    const string Select="SELECT a.*,c.full_name AS customer,sv.name AS service,st.full_name AS staff FROM appointments a JOIN customers c ON a.customer_id=c.id JOIN services sv ON a.service_id=sv.id JOIN staff st ON a.staff_id=st.id";
    public Row? Get(long id)=>db.Read(s=>s.One(Select+" WHERE a.id=@id",("@id",id)));
    public List<Row> List(string date="",string status="",string q="")=>db.Read(s=>s.Query(Select+" WHERE (@d='' OR a.date=@d) AND (@status='' OR a.status=@status) AND (a.code LIKE @q OR c.full_name LIKE @q OR sv.name LIKE @q OR st.full_name LIKE @q) ORDER BY a.date DESC,a.start_time",("@d",date),("@status",status),("@q","%"+q+"%")));
}
