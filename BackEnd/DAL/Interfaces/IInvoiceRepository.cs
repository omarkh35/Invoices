using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Threading.Tasks;
using DAL.Entities;


namespace DAL.Interfaces
{

   
        public interface IInvoiceRepository
        {
            // --- Core Invoice Management ---
            Task<Invoice> GetByIdAsync(int id);

            // This handles "View paid" vs "View unpaid/partial" via a status filter
            Task<IEnumerable<Invoice>> GetInvoicesAsync(int? direction, string status);

            // Important: Includes InvoiceItems and Payments for detailed view
            Task<Invoice> GetInvoiceDetailsAsync(int id);

            Task AddAsync(Invoice invoice);
            void Update(Invoice invoice); // EF tracks changes, usually no Task needed here

            // --- Search & Contact Specifics ---
            // Serves the "Search for a name and view all its invoices" feature
            Task<IEnumerable<Invoice>> GetByContactIdAsync(int contactId);

            // --- Financial Logic Helpers (The "Senior" Way) ---

            // Fetches all payments for an invoice to calculate remaining balance
            Task<decimal> GetTotalPaidForInvoiceAsync(int invoiceId);

            // Fetches Invoices for a specific date range for the Monthly Report
            Task<IEnumerable<Invoice>> GetInvoicesByDateRangeAsync(DateTime start, DateTime end, int? direction);

            // Fetches Payments for a specific date range (for the "Cash Received/Paid" logic)
            Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime start, DateTime end);

            Task SaveChangesAsync();
        }
    }


