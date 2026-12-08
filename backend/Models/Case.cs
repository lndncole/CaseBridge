namespace backend.Models;

public class Case
{
    public int Id { get; set; }
    public string DebtorName { get; set; } = "";
    public decimal OriginalBalance { get; set; }
    public decimal AmountPaid { get; set; }
    public string Status { get; set; } = "Open";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public decimal GetOutstandingBalance()
    {
        return OriginalBalance - AmountPaid;
    }
}