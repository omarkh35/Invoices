using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace DAL.Entities;

public partial class InvoiceItem
{
    [Key]
    public int ItemId { get; set; }

    [Required]
    public int InvoiceId { get; set; }

    [Required, StringLength(255)]
    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    // Calculated Property (Logic only, not in DB unless using Fluent API)
    public decimal SubTotal => Quantity * UnitPrice;

    [ForeignKey("InvoiceId")]
    public Invoice? Invoice { get; set; }
}
