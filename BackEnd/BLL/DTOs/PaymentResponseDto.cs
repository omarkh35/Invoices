namespace BLL.DTOs;

public class PaymentResponseDto
{
    public int PaymentId { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? Note { get; set; }
}
