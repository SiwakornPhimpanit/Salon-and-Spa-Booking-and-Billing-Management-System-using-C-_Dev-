using BloomCare.Data;
using BloomCare.Helpers;
using System.Globalization;
namespace BloomCare.Tests;
public sealed class TestDatabase:IDisposable {
    readonly string directory=Path.Combine(Path.GetTempPath(),"bloomcare-test-"+Guid.NewGuid());
    public Database Db {get;}
    public TestDatabase(){
        Db=new Database(Path.Combine(directory,"test.db"));new DatabaseSeeder(Db).Initialize(true);
    }
    public long CheckedIn(){
        return Db.Write(s=>{
            s.Exec("INSERT INTO appointments(code,customer_id,service_id,staff_id,date,start_time,end_time,price,duration,status,created_by) VALUES ('APT-TEST',1,1,1,@d,'09:00','09:45',35000,45,'CHECKED_IN',1)",("@d",ValidationHelper.Today));
            return s.LastId();
        });
    }
    public static string Tomorrow=>ValidationHelper.ThaiNow.AddDays(1).ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);
    public void Dispose(){Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();if(Directory.Exists(directory))Directory.Delete(directory,true);}
}
