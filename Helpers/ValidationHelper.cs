using System.Globalization;
namespace BloomCare.Helpers;
public sealed class RuleException(string message) : Exception(message) { }
public static class ValidationHelper
{
    public static void Require(bool condition,string message) { if(!condition) throw new RuleException(message); }
    public static string Required(string? value,string label,int max=150) {
        var v=(value??"").Trim(); Require(v.Length>0 && v.Length<=max,$"{label}: กรุณากรอกข้อมูลไม่เกิน {max} ตัวอักษร"); return v;
    }
    public static string Optional(string? value,int max=500) {
        var v=(value??"").Trim(); Require(v.Length<=max,$"ข้อมูลต้องไม่เกิน {max} ตัวอักษร"); return v;
    }
    public static long Satang(decimal value) {
        Require(value>=0 && value<=10000000m && decimal.Round(value,2)==value,"จำนวนเงินไม่ถูกต้อง (ทศนิยมไม่เกิน 2 ตำแหน่ง)");
        return (long)(value*100);
    }
    public static DateTime ThaiNow => DateTime.UtcNow.AddHours(7);
    public static string Today => ThaiNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    public static string Money(long satang) => (satang/100m).ToString("N2",CultureInfo.InvariantCulture);
}
