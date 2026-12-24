namespace BloomCare.Models;
public record Appointment(long CustomerId,long ServiceId,long StaffId,string Date,string StartTime,string Notes);
