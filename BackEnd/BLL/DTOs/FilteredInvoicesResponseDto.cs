namespace BLL.DTOs;

public class FilteredInvoicesResponseDto
{
    public decimal TotalSum { get; set; }
    public List<InvoiceResponseDto> Invoices { get; set; } = new();
}
