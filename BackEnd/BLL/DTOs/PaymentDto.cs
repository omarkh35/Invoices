


namespace BLL.DTOs;

public class PaymentCreateDto
{
    public int InvoiceId { get; set; }
    public decimal AmountPaid { get; set; }
    public string? Note { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
}
