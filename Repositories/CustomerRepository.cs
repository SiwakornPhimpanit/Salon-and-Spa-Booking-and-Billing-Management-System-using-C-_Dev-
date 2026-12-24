using BloomCare.Data;
using BloomCare.Models;
using BloomCare.Helpers;
using static BloomCare.Helpers.ValidationHelper;
namespace BloomCare.Repositories;
public sealed class CustomerRepository(Database db) {
    public Row? Get(long id)=>db.Read(s=>s.One("SELECT * FROM customers WHERE id=@id",("@id",id)));
    public List<Row> List(string q="",bool onlyActive=false)=>db.Read(s=>s.Query("SELECT * FROM customers WHERE (@active=0 OR active=1) AND (code LIKE @q OR full_name LIKE @q OR phone LIKE @q OR email LIKE @q OR notes LIKE @q) ORDER BY id DESC",("@q","%"+q+"%"),("@active",onlyActive)));
    public long Save(long actor,long id,Customer input) {
        var full_name=Required(input.FullName,"ชื่อ"); var phone=Required(input.Phone,"เบอร์โทร",30);
        var email=Optional(input.Email,150); var notes=Optional(input.Notes,500);
        Require(string.IsNullOrEmpty(email)||System.Net.Mail.MailAddress.TryCreate(email,out _),"อีเมลไม่ถูกต้อง");
        return db.Write(s=>{
            Require(s.Scalar("SELECT COUNT(*) FROM customers WHERE phone=@phone AND id<>@id",("@phone",phone),("@id",id))==0,"เบอร์โทรซ้ำ");
            if(id==0) {
                s.Exec("INSERT INTO customers(code,full_name,phone,email,notes,active) VALUES (@code,@full_name,@phone,@email,@notes,@active)",("@code",CodeGenerator.Next(s,"customers","CUST-",4)),("@full_name",full_name),("@phone",phone),("@email",email),("@notes",notes),("@active",input.Active));
                id=s.LastId();
            } else {
                Require(s.Scalar("SELECT COUNT(*) FROM customers WHERE id=@id",("@id",id))==1,"ไม่พบข้อมูล");
                if(!input.Active) Require(s.Scalar("SELECT COUNT(*) FROM appointments WHERE customer_id=@id AND status IN ('SCHEDULED','CHECKED_IN')",("@id",id))==0,"ยังมีการจองที่ใช้งานอยู่");
                s.Exec("UPDATE customers SET full_name=@full_name,phone=@phone,email=@email,notes=@notes,active=@active WHERE id=@id",("@full_name",full_name),("@phone",phone),("@email",email),("@notes",notes),("@active",input.Active),("@id",id));
            }
            AuditLogRepository.Add(s,actor,"SAVE","customers",id);
            return id;
        });
    }
}
