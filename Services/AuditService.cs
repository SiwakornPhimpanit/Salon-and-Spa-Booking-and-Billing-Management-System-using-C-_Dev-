using BloomCare.Data;
using BloomCare.Repositories;
namespace BloomCare.Services;
public sealed class AuditService(Database db) {
    public void Record(long? user,string action,string entity,long? id,string details="") => db.Write(s=>{AuditLogRepository.Add(s,user,action,entity,id,details);return 0;});
}
