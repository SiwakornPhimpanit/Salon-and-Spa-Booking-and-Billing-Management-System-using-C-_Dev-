using BloomCare.Helpers;
namespace BloomCare.Data;
public sealed class DatabaseSeeder(Database db)
{
    public void Initialize(bool development) {
        db.Initialize();
        db.Write(s => {
            if(s.Scalar("SELECT COUNT(*) FROM users")==0) {
                var password=Environment.GetEnvironmentVariable("BLOOMCARE_ADMIN_PASSWORD");
                if(string.IsNullOrWhiteSpace(password)) {
                    if(!development) throw new InvalidOperationException("Set BLOOMCARE_ADMIN_PASSWORD (at least 12 characters) before first production startup.");
                    password="DemoAdmin!2026";
                }
                if(password.Length<12) throw new InvalidOperationException("Admin password must contain at least 12 characters.");
                s.Exec("INSERT INTO users(username,full_name,password_hash,role,security_stamp) VALUES (@u,@n,@p,'ADMIN',@t)",("@u","admin"),("@n","Administrator"),("@p",PasswordHelper.Hash(password)),("@t",Guid.NewGuid().ToString()));
                if(development) {
                    s.Exec("INSERT INTO users(username,full_name,password_hash,role,security_stamp) VALUES ('desk','Receptionist',@p,'RECEPTIONIST',@t)",("@p",PasswordHelper.Hash("DemoDesk!2026")),("@t",Guid.NewGuid().ToString()));
                    s.Exec("INSERT INTO customers(code,full_name,phone) VALUES ('CUST-0001','ลูกค้าตัวอย่าง','0800000001')");
                    s.Exec("INSERT INTO staff(code,full_name,specialty) VALUES ('STF-001','พนักงานตัวอย่าง','Hair & Spa')");
                    s.Exec("INSERT INTO services(code,name,category,duration,price) VALUES ('SVC-001','Hair Cut','Hair',45,35000),('SVC-002','Thai Massage','Spa',60,60000),('SVC-003','Facial Spa','Spa',90,90000)");
                }
            }
            return 0;
        });
    }
}
