using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities;

public partial class Invoice
{
    [Key]
    public int InvoiceId { get; set; }

    [Required]
    public int ContactId { get; set; }

    [Required]
    public int Direction { get; set; } // 0: Income, 1: Expense

    public DateTime IssueDate { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [Required, StringLength(20)]
    public string Status { get; set; } = "Unpaid"; // Unpaid, Partial, Paid

    // Navigation Properties
    [ForeignKey("ContactId")]
    public Contact? Contact { get; set; }
    public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
