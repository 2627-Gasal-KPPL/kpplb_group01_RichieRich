namespace RichieRich.Models;

// satu entri riwayat (SETOR atau REFUND), immutable
public sealed class DepositLog
{
    public int Id { get; }
    public int PlanId { get; }
    public string PlanName { get; }
    public string Category { get; }
    public DepositType Type { get; }
    public long Amount { get; }
    public DateTime DepositDate { get; }

    public DepositLog(int id, int planId, string planName, string category,
                      DepositType type, long amount, DateTime depositDate)
    {
        if (amount <= 0)
            throw new ArgumentException("Nominal transaksi harus lebih dari 0.", nameof(amount));

        Id = id;
        PlanId = planId;
        PlanName = planName;
        Category = category;
        Type = type;
        Amount = amount;
        DepositDate = depositDate.Date;
    }
}