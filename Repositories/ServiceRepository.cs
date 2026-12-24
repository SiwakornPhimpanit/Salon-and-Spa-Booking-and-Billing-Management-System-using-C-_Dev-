using BloomCare.Data;
using BloomCare.Models;
using BloomCare.Helpers;
using static BloomCare.Helpers.ValidationHelper;
namespace BloomCare.Repositories;
public sealed class ServiceRepository(Database db) {
    public Row? Get(long id)=>db.Read(s=>s.One("SELECT * FROM services WHERE id=@id",("@id",id)));
    public List<Row> List(string q="",bool onlyActive=false)=>db.Read(s=>s.Query("SELECT * FROM services WHERE (@active=0 OR active=1) AND (code LIKE @q OR name LIKE @q OR category LIKE @q) ORDER BY id DESC",("@q","%"+q+"%"),("@active",onlyActive)));
    public long Save(long actor,long id,Service input) {
        var name=Required(input.Name,"ชื่อบริการ"); var category=Required(input.Category,"หมวดหมู่");
        var duration=input.Duration; Require(duration>=15 && duration<=660 && duration%15==0,"ระยะเวลาต้องเป็นช่วงละ 15 นาที");
        var price=Satang(input.Price);
        return db.Write(s=>{
            Require(s.Scalar("SELECT COUNT(*) FROM services WHERE name=@name AND id<>@id",("@name",name),("@id",id))==0,"ชื่อบริการซ้ำ");
            if(id==0) {
                s.Exec("INSERT INTO services(code,name,category,duration,price,active) VALUES (@code,@name,@category,@duration,@price,@active)",("@code",CodeGenerator.Next(s,"services","SVC-",3)),("@name",name),("@category",category),("@duration",duration),("@price",price),("@active",input.Active));
                id=s.LastId();
            } else {
                Require(s.Scalar("SELECT COUNT(*) FROM services WHERE id=@id",("@id",id))==1,"ไม่พบข้อมูล");
                if(!input.Active) Require(s.Scalar("SELECT COUNT(*) FROM appointments WHERE service_id=@id AND status IN ('SCHEDULED','CHECKED_IN')",("@id",id))==0,"ยังมีการจองที่ใช้งานอยู่");
                s.Exec("UPDATE services SET name=@name,category=@category,duration=@duration,price=@price,active=@active WHERE id=@id",("@name",name),("@category",category),("@duration",duration),("@price",price),("@active",input.Active),("@id",id));
            }
            AuditLogRepository.Add(s,actor,"SAVE","services",id);
            return id;
        });
    }
}
