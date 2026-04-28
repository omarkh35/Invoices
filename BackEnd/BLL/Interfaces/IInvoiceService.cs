using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IInvoiceService
    {
        // Core Logic
        Task<InvoiceResponseDto> CreateInvoiceAsync(InvoiceCreateDto dto);
        Task<InvoiceResponseDto> AddPaymentAsync(PaymentCreateDto dto);

        // Retrieval Logic
        Task<IEnumerable<InvoiceResponseDto>> GetAllInvoicesAsync(int? direction, string? status);
        Task<InvoiceResponseDto?> GetInvoiceDetailsAsync(int id);

        // Specialized Logic for your requirements
        Task<IEnumerable<InvoiceResponseDto>> GetInvoicesByContactAsync(int contactId);

        Task<IEnumerable<PaymentResponseDto>> GetPaymentsByInvoiceIdAsync(int invoiceId);

    }
}
