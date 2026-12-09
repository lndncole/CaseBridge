namespace backend.Models;

public class Case
{
    public int Id { get; set; }
    public string DebtorName { get; set; } = "";
    public long OriginalBalanceCents { get; set; }
    public long AmountPaidCents { get; set; }
    public string Status { get; set; } = "Open";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public decimal OriginalBalance
    {
        get { return OriginalBalanceCents / 100m; }
    }

    public decimal AmountPaid
    {
        get { return AmountPaidCents / 100m; }
    }

    public decimal OutstandingBalance
    {
        get { return OriginalBalance - AmountPaid; }
    }
}