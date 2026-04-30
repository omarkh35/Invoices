using Microsoft.AspNetCore.Mvc;
using BLL.DTOs;
using BLL.Interfaces;
using BLL.Services;

namespace Invoices.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController : Controller
    {
        private readonly IInvoiceService _invoiceService;

        public InvoicesController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(InvoiceCreateDto dto)
        {
            try
            {
                var result = await _invoiceService.CreateInvoiceAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Returns the custom message "There is no user by this name..."
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? direction, [FromQuery] string? status)
        {
            var result = await _invoiceService.GetAllInvoicesAsync(direction, status);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var result = await _invoiceService.GetInvoiceDetailsAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost("pay")]
        public async Task<IActionResult> AddPayment(PaymentCreateDto dto)
        {
            var result = await _invoiceService.AddPaymentAsync(dto);
            return Ok(result);
        }


        [HttpGet("{id}/payments")]
        public async Task<IActionResult> GetPayments(int id)
        {
            var result = await _invoiceService.GetPaymentsByInvoiceIdAsync(id);
            return Ok(result);
        }


        [HttpGet("contact/{contactId}/filtered")]
        public async Task<IActionResult> GetFilteredInvoices(int contactId,
    [FromQuery] int direction,
    [FromQuery] bool isPaid)
        {
            var result = await _invoiceService.GetFilteredInvoicesByContactAsync(contactId, direction, isPaid);
            return Ok(result);
        }


    }

}
