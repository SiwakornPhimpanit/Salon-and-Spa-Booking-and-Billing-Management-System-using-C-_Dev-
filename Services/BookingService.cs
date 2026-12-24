using BloomCare.Data;
using BloomCare.Helpers;
using BloomCare.Models;
using BloomCare.Repositories;
using System.Globalization;
using static BloomCare.Helpers.ValidationHelper;
namespace BloomCare.Services;
public sealed class BookingService(Database db) {
    public long Save(long actor,long id,Appointment input) {
        Require(DateOnly.TryParseExact(input.Date,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var date),"วันที่ไม่ถูกต้อง");
        Require(date>=DateOnly.FromDateTime(ThaiNow),"ไม่สามารถจองย้อนหลัง");
        Require(TimeOnly.TryParseExact(input.StartTime,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out var start),"เวลาไม่ถูกต้อง");
        Require(start>=new TimeOnly(9,0)&&start<=new TimeOnly(19,0)&&start.Minute%15==0,"เลือกเวลา 09:00–19:00 เป็นช่วงละ 15 นาที");
        Require(date.ToDateTime(start)>=ThaiNow.AddSeconds(-30),"ไม่สามารถจองเวลาที่ผ่านมาแล้ว");
        var notes=Optional(input.Notes);
        return db.Write(s=>{
            if(id>0) Require(s.Scalar("SELECT COUNT(*) FROM appointments WHERE id=@id AND status='SCHEDULED'",("@id",id))==1,"แก้ไขได้เฉพาะรายการที่จองแล้ว");
            Require(s.Scalar("SELECT COUNT(*) FROM customers WHERE id=@id AND active=1",("@id",input.CustomerId))==1,"ลูกค้าไม่พร้อมใช้งาน");
            Require(s.Scalar("SELECT COUNT(*) FROM staff WHERE id=@id AND active=1",("@id",input.StaffId))==1,"พนักงานไม่พร้อมใช้งาน");
            var sv=s.One("SELECT * FROM services WHERE id=@id AND active=1",("@id",input.ServiceId))??throw new RuleException("บริการไม่พร้อมใช้งาน");
            int duration=(int)sv.Num("duration"); long price=sv.Num("price");
            var end=start.ToTimeSpan().Add(TimeSpan.FromMinutes(duration));
            Require(end<=TimeSpan.FromHours(20),"บริการจะสิ้นสุดหลังปิดร้าน");
            string startText=start.ToString("HH:mm",CultureInfo.InvariantCulture), endText=TimeOnly.FromTimeSpan(end).ToString("HH:mm",CultureInfo.InvariantCulture);
            var conflict=s.One("SELECT code FROM appointments WHERE id<>@id AND date=@d AND status NOT IN ('CANCELLED','NO_SHOW') AND start_time<@end AND end_time>@start AND (customer_id=@c OR staff_id=@st)",("@id",id),("@d",input.Date),("@end",endText),("@start",startText),("@c",input.CustomerId),("@st",input.StaffId));
            Require(conflict==null,"คิวซ้ำกับ "+(conflict?.Str("code")??""));
            (string,object?)[] args=[("@c",input.CustomerId),("@sv",input.ServiceId),("@st",input.StaffId),("@d",input.Date),("@start",startText),("@end",endText),("@p",price),("@duration",duration),("@n",notes)];
            if(id==0) {
                s.Exec("INSERT INTO appointments(code,customer_id,service_id,staff_id,date,start_time,end_time,price,duration,notes,created_by) VALUES (@code,@c,@sv,@st,@d,@start,@end,@p,@duration,@n,@actor)",[..args,("@code",CodeGenerator.Next(s,"appointments","APT-")),("@actor",actor)]);
                id=s.LastId();
            } else s.Exec("UPDATE appointments SET customer_id=@c,service_id=@sv,staff_id=@st,date=@d,start_time=@start,end_time=@end,price=@p,duration=@duration,notes=@n WHERE id=@id",[..args,("@id",id)]);
            AuditLogRepository.Add(s,actor,"BOOK","appointments",id);
            return id;
        });
    }
    public void ChangeStatus(long actor,long id,string target) {
        db.Write(s=>{
            var a=s.One("SELECT * FROM appointments WHERE id=@id",("@id",id))??throw new RuleException("ไม่พบการจอง");
            var current=a.Str("status");
            bool allowed=(current,target) is ("SCHEDULED","CHECKED_IN") or ("SCHEDULED","CANCELLED") or ("SCHEDULED","NO_SHOW") or ("CHECKED_IN","CANCELLED");
            Require(allowed,"ไม่สามารถเปลี่ยนสถานะนี้ได้");
            if(target=="CHECKED_IN")Require(a.Str("date")==Today,"Check-in ได้ในวันนัดหมาย");
            if(target=="NO_SHOW")Require(string.CompareOrdinal(a.Str("date")+" "+a.Str("start_time"),ThaiNow.ToString("yyyy-MM-dd HH:mm",CultureInfo.InvariantCulture))<=0,"ยังไม่ถึงเวลานัดหมาย");
            s.Exec("UPDATE appointments SET status=@s WHERE id=@id",("@s",target),("@id",id));
            AuditLogRepository.Add(s,actor,target,"appointments",id);
            return 0;
        });
    }
}
