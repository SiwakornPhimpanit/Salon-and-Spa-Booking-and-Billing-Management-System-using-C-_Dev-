using BloomCare.Data;
using BloomCare.Models;
using BloomCare.Helpers;
using static BloomCare.Helpers.ValidationHelper;
namespace BloomCare.Repositories;
public sealed class UserRepository(Database db) {
    public Row? Get(long id)=>db.Read(s=>s.One("SELECT * FROM users WHERE id=@id",("@id",id)));
    public Row? Find(string username)=>db.Read(s=>s.One("SELECT * FROM users WHERE username=@u",("@u",username)));
    public List<Row> List()=>db.Read(s=>s.Query("SELECT id,username,full_name,role,active,created_at FROM users ORDER BY id"));
    public long Save(long actor,long id,User input,string? password) {
        var name=Required(input.FullName,"ชื่อ"); var username=Required(input.Username,"ชื่อผู้ใช้",50);
        Require(input.Role is "ADMIN" or "RECEPTIONIST","สิทธิ์ไม่ถูกต้อง");
        return db.Write(s=>{
            Require(s.Scalar("SELECT COUNT(*) FROM users WHERE id=@id AND role='ADMIN' AND active=1",("@id",actor))==1,"ต้องเป็นผู้ดูแลระบบ");
            Require(s.Scalar("SELECT COUNT(*) FROM users WHERE username=@u AND id<>@id",("@u",username),("@id",id))==0,"ชื่อผู้ใช้นี้ถูกใช้แล้ว");
            if(id==0) {
                Require(password is {Length:>=12 and <=200},"รหัสผ่านต้องมี 12–200 ตัวอักษร");
                s.Exec("INSERT INTO users(username,full_name,password_hash,role,active,security_stamp) VALUES (@u,@n,@p,@r,@a,@t)",("@u",username),("@n",name),("@p",PasswordHelper.Hash(password!)),("@r",input.Role),("@a",input.Active),("@t",Guid.NewGuid().ToString()));
                id=s.LastId();
            } else {
                var old=s.One("SELECT * FROM users WHERE id=@id",("@id",id))??throw new RuleException("ไม่พบผู้ใช้");
                Require(id!=actor || (input.Active && input.Role=="ADMIN"),"ไม่สามารถลดสิทธิ์หรือปิดบัญชีตนเอง");
                if(old.Bool("active") && old.Str("role")=="ADMIN" && (!input.Active || input.Role!="ADMIN"))
                    Require(s.Scalar("SELECT COUNT(*) FROM users WHERE role='ADMIN' AND active=1")>1,"ต้องเหลือผู้ดูแลระบบอย่างน้อยหนึ่งคน");
                var hash=old.Str("password_hash");
                if(!string.IsNullOrEmpty(password)){Require(password.Length>=12 && password.Length<=200,"รหัสผ่านต้องมี 12–200 ตัวอักษร");hash=PasswordHelper.Hash(password);}
                s.Exec("UPDATE users SET username=@u,full_name=@n,role=@r,active=@a,password_hash=@p,security_stamp=@t WHERE id=@id",("@u",username),("@n",name),("@r",input.Role),("@a",input.Active),("@p",hash),("@t",Guid.NewGuid().ToString()),("@id",id));
            }
            AuditLogRepository.Add(s,actor,"SAVE","users",id);
            return id;
        });
    }
}
