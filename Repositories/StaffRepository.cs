using BloomCare.Data;
using BloomCare.Models;
using BloomCare.Helpers;
using static BloomCare.Helpers.ValidationHelper;
namespace BloomCare.Repositories;
public sealed class StaffRepository(Database db) {
    public Row? Get(long id)=>db.Read(s=>s.One("SELECT * FROM staff WHERE id=@id",("@id",id)));
    public List<Row> List(string q="",bool onlyActive=false)=>db.Read(s=>s.Query("SELECT * FROM staff WHERE (@active=0 OR active=1) AND (code LIKE @q OR full_name LIKE @q OR specialty LIKE @q OR phone LIKE @q) ORDER BY id DESC",("@q","%"+q+"%"),("@active",onlyActive)));
    public long Save(long actor,long id,Staff input) {
        var full_name=Required(input.FullName,"ชื่อ"); var specialty=Required(input.Specialty,"ความเชี่ยวชาญ"); var phone=Optional(input.Phone,30);
        return db.Write(s=>{
            
            if(id==0) {
                s.Exec("INSERT INTO staff(code,full_name,specialty,phone,active) VALUES (@code,@full_name,@specialty,@phone,@active)",("@code",CodeGenerator.Next(s,"staff","STF-",3)),("@full_name",full_name),("@specialty",specialty),("@phone",phone),("@active",input.Active));
                id=s.LastId();
            } else {
                Require(s.Scalar("SELECT COUNT(*) FROM staff WHERE id=@id",("@id",id))==1,"ไม่พบข้อมูล");
                if(!input.Active) Require(s.Scalar("SELECT COUNT(*) FROM appointments WHERE staff_id=@id AND status IN ('SCHEDULED','CHECKED_IN')",("@id",id))==0,"ยังมีการจองที่ใช้งานอยู่");
                s.Exec("UPDATE staff SET full_name=@full_name,specialty=@specialty,phone=@phone,active=@active WHERE id=@id",("@full_name",full_name),("@specialty",specialty),("@phone",phone),("@active",input.Active),("@id",id));
            }
            AuditLogRepository.Add(s,actor,"SAVE","staff",id);
            return id;
        });
    }
}
