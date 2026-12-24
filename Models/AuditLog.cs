namespace BloomCare.Models;
public record AuditLog(long? UserId,string Action,string Entity,long? EntityId,string Details);
