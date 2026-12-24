namespace BloomCare.Models;
public record Payment(long InvoiceId,decimal Amount,string Method,string Reference);
