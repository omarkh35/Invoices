


namespace BLL.DTOs;

public class InvoiceCreateDto
{
    public string CustomerName { get; set; } = string.Empty;
    public int Direction { get; set; } // 0: Sale, 1: Purchase
    public List<InvoiceItemCreateDto> Items { get; set; } = new();
}

public class InvoiceItemCreateDto
{
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class InvoiceResponseDto
{
    public int InvoiceId { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public int Direction { get; set; }
    public DateTime IssueDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal RemainingBalance => TotalAmount - AmountPaid;
    public string Status { get; set; } = string.Empty;
    public List<InvoiceItemResponseDto> Items { get; set; } = new();
}

public class InvoiceItemResponseDto
{
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal => Quantity * UnitPrice;
}
