using BLL.DTOs;
using BLL.Interfaces;
using DAL.Interfaces;

namespace BLL.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IInvoiceRepository _invoiceRepo;

        public DashboardService(IInvoiceRepository invoiceRepo)
        {
            _invoiceRepo = invoiceRepo;
        }

        public async Task<DashboardStatsDto> GetMonthlyStatsAsync(int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            // Fetch all invoices and payments for this specific month range
            var invoices = await _invoiceRepo.GetInvoicesByDateRangeAsync(startDate, endDate, null);
            var payments = await _invoiceRepo.GetPaymentsByDateRangeAsync(startDate, endDate);

            // 1. Money People Owe Me (Receivables from Sales)
            var totalReceivable = invoices
                .Where(i => i.Direction == 0 && i.Status != "Paid")
                .Sum(i => i.TotalAmount);

            // 2. Money I Owe People (Payables from Expenses)
            var totalPayable = invoices
                .Where(i => i.Direction == 1 && i.Status != "Paid")
                .Sum(i => i.TotalAmount);

            // 3. Actual Cash in hand (from payments received on Sales)
            // We use .Invoice.Direction to see if that payment was for a sale or expense
            var actualCashIn = payments
                .Where(p => p.Invoice?.Direction == 0)
                .Sum(p => p.AmountPaid);

            var actualCashOut = payments
                .Where(p => p.Invoice?.Direction == 1)
                .Sum(p => p.AmountPaid);

            return new DashboardStatsDto
            {
                MonthName = startDate.ToString("MMMM yyyy"),
                TotalReceivable = totalReceivable,
                TotalPayable = totalPayable,
                ActualCashIn = actualCashIn,
                ActualCashOut = actualCashOut,
                // Formula: (Cash In + Receivables) - (Cash Out + Payables)
                NetPosition = (actualCashIn + totalReceivable) - (actualCashOut + totalPayable)
            };
        }
    }
}
