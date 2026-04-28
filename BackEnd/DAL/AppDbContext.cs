using System;
using System.Collections.Generic;
using DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceItem> InvoiceItems { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Direction Constraint (0 or 1)
        modelBuilder.Entity<Invoice>()
            .ToTable(b => b.HasCheckConstraint("CHK_Direction", "[Direction] IN (0, 1)"));

        // Non-negative TotalAmount
        modelBuilder.Entity<Invoice>()
            .ToTable(b => b.HasCheckConstraint("CHK_TotalAmount", "[TotalAmount] >= 0"));

        // Positive Quantity and Price
        modelBuilder.Entity<InvoiceItem>()
            .ToTable(b => b.HasCheckConstraint("CHK_Qty", "[Quantity] > 0"))
            .ToTable(b => b.HasCheckConstraint("CHK_Price", "[UnitPrice] >= 0"));

        base.OnModelCreating(modelBuilder);


        // 1. Seed Contacts
        modelBuilder.Entity<Contact>().HasData(
            new Contact { ContactId = 1, FullName = "Ahmad Retail", PhoneNumber = "555-0101" },
            new Contact { ContactId = 2, FullName = "Global Coffee Suppliers", PhoneNumber = "555-0103" }
        );

        // 2. Seed Invoices
        modelBuilder.Entity<Invoice>().HasData(
            new Invoice
            {
                InvoiceId = 1,
                ContactId = 1,
                Direction = 0,
                TotalAmount = 500,
                Status = "Paid",
                IssueDate = new DateTime(2024, 3, 1)
            },
            new Invoice
            {
                InvoiceId = 2,
                ContactId = 2,
                Direction = 1,
                TotalAmount = 1200,
                Status = "Unpaid",
                IssueDate = new DateTime(2024, 3, 5)
            }
        );

        // 3. Seed Payments (For the "Paid" invoice)
        modelBuilder.Entity<Payment>().HasData(
            new Payment { PaymentId = 1, InvoiceId = 1, AmountPaid = 500, PaymentDate = new DateTime(2024, 3, 2), Note = "Full Payment" }
        );


    }
}
