using BloomCare.Data;
namespace BloomCare.Repositories;
public sealed class AuditLogRepository(Database db) {
    public List<Row> List()=>db.Read(s=>s.Query("SELECT a.*,u.username FROM audit_logs a LEFT JOIN users u ON a.user_id=u.id ORDER BY a.id DESC LIMIT 500"));
    public static void Add(DbSession s,long? actor,string action,string entity,long? id,string details="")=>s.Exec("INSERT INTO audit_logs(user_id,action,entity,entity_id,details) VALUES (@u,@a,@e,@id,@d)",("@u",actor),("@a",action),("@e",entity),("@id",id),("@d",details));
}
