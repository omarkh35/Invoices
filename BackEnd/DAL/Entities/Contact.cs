using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.Entities;

public partial class Contact
{
    public int ContactId { get; set; }
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;
    [StringLength(20)]
    public string? PhoneNumber { get; set; }
   
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Property
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}

