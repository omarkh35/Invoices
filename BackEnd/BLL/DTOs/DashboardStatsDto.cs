namespace BLL.DTOs;

public class ContactDto
{
    public int ContactId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    // Used for the "Summary per person" feature
    public decimal TotalOwedToBusiness { get; set; }
    public decimal TotalBusinessOwesThem { get; set; }
}

public class UpdateContactDto
{
    public int ContactId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
   
}


public class DashboardStatsDto
{
    public decimal TotalReceivable { get; set; } // What people owe me
    public decimal TotalPayable { get; set; }    // What I owe people
    public decimal ActualCashIn { get; set; }    // Real money received
    public decimal ActualCashOut { get; set; }   // Real money paid
    public decimal NetPosition { get; set; }     // The "Senior" formula we discussed
    public string MonthName { get; set; } = string.Empty;
}
