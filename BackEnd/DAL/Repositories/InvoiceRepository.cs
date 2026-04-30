using DAL.Interfaces;
using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly AppDbContext _context;

        public InvoiceRepository(AppDbContext context)
        {
            _context = context;
        }

        // 1. Core Management
        public async Task<Invoice?> GetByIdAsync(int id)
        {
            return await _context.Invoices.FindAsync(id);
        }

        public async Task<IEnumerable<Invoice>> GetInvoicesAsync(int? direction, string status)
        {
            var query = _context.Invoices
       .Include(i => i.Contact)  // CRITICAL: This pulls the Contact name from the database
       .Include(i => i.Payments) // Needed for the AmountPaid calculation
       .AsQueryable();

            if (direction.HasValue)
                query = query.Where(i => i.Direction == direction.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(i => i.Status == status);

            return await query.ToListAsync();
        }

        public async Task<Invoice?> GetInvoiceDetailsAsync(int id)
        {
            // Eager loading: Includes items and payments in one SQL query
            return await _context.Invoices
                .Include(i => i.Items)
                .Include(i => i.Payments)
                .Include(i => i.Contact)
                .FirstOrDefaultAsync(i => i.InvoiceId == id);
        }

        public async Task AddAsync(Invoice invoice)
        {
            await _context.Invoices.AddAsync(invoice);
        }

        public void Update(Invoice invoice)
        {
            _context.Invoices.Update(invoice);
        }

        // 2. Search & Contact Specifics
        public async Task<IEnumerable<Invoice>> GetByContactIdAsync(int contactId)
        {
            return await _context.Invoices
                .Include(i => i.Contact)
                .Include(i => i.Payments)
                .Where(i => i.ContactId == contactId)
                .ToListAsync();
        }

        // 3. Financial Logic Helpers
        public async Task<decimal> GetTotalPaidForInvoiceAsync(int invoiceId)
        {
            return await _context.Payments
                .Where(p => p.InvoiceId == invoiceId)
                .SumAsync(p => p.AmountPaid);
        }

        public async Task<IEnumerable<Invoice>> GetInvoicesByDateRangeAsync(DateTime start, DateTime end, int? direction)
        {
            var query = _context.Invoices.Where(i => i.IssueDate >= start && i.IssueDate <= end);

            if (direction.HasValue)
                query = query.Where(i => i.Direction == direction.Value);

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime start, DateTime end)
        {
            return await _context.Payments
                .Where(p => p.PaymentDate >= start && p.PaymentDate <= end)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}