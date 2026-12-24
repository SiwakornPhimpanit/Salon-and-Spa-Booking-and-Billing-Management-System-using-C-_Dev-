namespace BloomCare.Models;
public record Invoice(long Id,long Subtotal,long Discount,long Total,long AmountPaid,string Status);
