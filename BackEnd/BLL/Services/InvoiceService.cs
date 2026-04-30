using BLL.DTOs;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;

namespace BLL.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepo;
        private readonly IContactRepository _contactRepo; // Added this

        // Inject both repositories here
        public InvoiceService(IInvoiceRepository invoiceRepo, IContactRepository contactRepo)
        {
            _invoiceRepo = invoiceRepo;
            _contactRepo = contactRepo;
        }

        public async Task<InvoiceResponseDto> CreateInvoiceAsync(InvoiceCreateDto dto)
        {

            var contact = await _contactRepo.GetByNameAsync(dto.CustomerName);

            // 2. Deny and throw exception if not found
            if (contact == null)
            {
                throw new Exception($"There is no user by the name '{dto.CustomerName}'. Please create the contact first.");
            }


            // 1. Map DTO to Entity
            var invoice = new Invoice
            {
                ContactId = contact.ContactId,
                Direction = dto.Direction,
                IssueDate = DateTime.UtcNow,
                Status = "Unpaid",
                Items = dto.Items.Select(item => new InvoiceItem
                {
                    Description = item.Description,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            };

            // 2. Calculate TotalAmount (Senior Move: Don't trust the frontend, calculate it here)
            invoice.TotalAmount = invoice.Items.Sum(x => x.Quantity * x.UnitPrice);

            // 3. Save to DB
            await _invoiceRepo.AddAsync(invoice);
            await _invoiceRepo.SaveChangesAsync();

            // 4. Return the response (You'd usually use AutoMapper here, but doing it manually for clarity)
            return await GetInvoiceDetailsAsync(invoice.InvoiceId);
        }

        public async Task<InvoiceResponseDto> AddPaymentAsync(PaymentCreateDto dto)
        {
            var invoice = await _invoiceRepo.GetInvoiceDetailsAsync(dto.InvoiceId);
            if (invoice == null) throw new Exception("Invoice not found");

            // 1. Record the Payment
            var payment = new Payment
            {
                InvoiceId = dto.InvoiceId,
                AmountPaid = dto.AmountPaid,
                PaymentDate = dto.PaymentDate,
                Note = dto.Note
            };

            invoice.Payments.Add(payment);

            // 2. Logic for Partial vs Full Payment
            decimal totalPaid = invoice.Payments.Sum(p => p.AmountPaid);

            if (totalPaid >= invoice.TotalAmount)
                invoice.Status = "Paid";
            else if (totalPaid > 0)
                invoice.Status = "Partial";

            // 3. Update and Save
            _invoiceRepo.Update(invoice);
            await _invoiceRepo.SaveChangesAsync();

            return await GetInvoiceDetailsAsync(invoice.InvoiceId);
        }


        public async Task<InvoiceResponseDto?> GetInvoiceDetailsAsync(int id)
        {
            var invoice = await _invoiceRepo.GetInvoiceDetailsAsync(id);
            if (invoice == null) return null;

            return new InvoiceResponseDto
            {
                InvoiceId = invoice.InvoiceId,
                ContactName = invoice.Contact?.FullName ?? "Unknown",
                Direction = invoice.Direction,
                IssueDate = invoice.IssueDate,
                TotalAmount = invoice.TotalAmount,
                AmountPaid = invoice.Payments.Sum(p => p.AmountPaid),
                Status = invoice.Status,
                Items = invoice.Items.Select(x => new InvoiceItemResponseDto
                {
                    Description = x.Description,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice
                }).ToList()
            };
        }

        public async Task<IEnumerable<InvoiceResponseDto>> GetAllInvoicesAsync(int? direction, string? status)
        {
            // 1. Get raw data from Repository
            var invoices = await _invoiceRepo.GetInvoicesAsync(direction, status);

            // 2. Map to DTOs (Senior Tip: We do the calculation for AmountPaid here)
            return invoices.Select(i => new InvoiceResponseDto
            {
                InvoiceId = i.InvoiceId,
                ContactName = i.Contact?.FullName ?? "Unknown",
                Direction = i.Direction,
                IssueDate = i.IssueDate,
                TotalAmount = i.TotalAmount,
                // We sum the payments stored in the navigation property
                AmountPaid = i.Payments.Sum(p => p.AmountPaid),
                Status = i.Status
            }).ToList();
        }

        public async Task<IEnumerable<InvoiceResponseDto>> GetInvoicesByContactAsync(int contactId)
        {
            var invoices = await _invoiceRepo.GetByContactIdAsync(contactId);

            return invoices.Select(i => new InvoiceResponseDto
            {
                InvoiceId = i.InvoiceId,
                Direction = i.Direction,
                IssueDate = i.IssueDate,
                TotalAmount = i.TotalAmount,
                AmountPaid = i.Payments.Sum(p => p.AmountPaid),
                Status = i.Status
            }).ToList();
        }


        public async Task<FilteredInvoicesResponseDto> GetFilteredInvoicesByContactAsync(int contactId, int direction, bool isPaid)
        {
            // 1. Fetch invoices from Repo
            var invoices = await _invoiceRepo.GetByContactIdAsync(contactId);

            // 2. Filter by Direction
            var query = invoices.Where(i => i.Direction == direction);

            // 3. Filter by Status
            if (isPaid)
            {
                query = query.Where(i => i.Status == "Paid");
            }
            else
            {
                query = query.Where(i => i.Status == "Unpaid" || i.Status == "Partial");
            }

            var filteredList = query.ToList();

            // 4. Calculate the sum of the filtered invoices
            decimal totalSum = filteredList.Sum(i => i.TotalAmount);

            // 5. Map to the new wrapper DTO
            return new FilteredInvoicesResponseDto
            {
                TotalSum = totalSum,
                Invoices = filteredList.Select(i => new InvoiceResponseDto
                {
                    InvoiceId = i.InvoiceId,
                    ContactName = i.Contact?.FullName ?? "Unknown",
                    Direction = i.Direction,
                    IssueDate = i.IssueDate,
                    TotalAmount = i.TotalAmount,
                    AmountPaid = i.Payments.Sum(p => p.AmountPaid),
                    Status = i.Status
                }).ToList()
            };
        }


        public async Task<IEnumerable<PaymentResponseDto>> GetPaymentsByInvoiceIdAsync(int invoiceId)
        {
            // We reuse the repository to get the invoice details including payments
            var invoice = await _invoiceRepo.GetInvoiceDetailsAsync(invoiceId);

            if (invoice == null) return new List<PaymentResponseDto>();

            return invoice.Payments.Select(p => new PaymentResponseDto
            {
                PaymentId = p.PaymentId,
                AmountPaid = p.AmountPaid,
                PaymentDate = p.PaymentDate,
                Note = p.Note
            }).OrderByDescending(p => p.PaymentDate).ToList(); // Latest payments first
        }




    }
}
