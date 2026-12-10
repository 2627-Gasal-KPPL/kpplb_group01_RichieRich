using RichieRich.Helpers;

namespace RichieRich.Models;

public sealed class Account
{
    private const int MinId = 1;

    public long Balance { get; private set; }
    public int NextPlanId { get; private set; }
    public int NextLogId { get; private set; }

    public Account(long balance = 0, int nextPlanId = MinId, int nextLogId = MinId)
    {
        if (balance < 0)
            throw new ArgumentException("Saldo tidak boleh negatif.", nameof(balance));
        if (nextPlanId < MinId)
            throw new ArgumentException($"Next plan ID minimal {MinId}.", nameof(nextPlanId));
        if (nextLogId < MinId)
            throw new ArgumentException($"Next log ID minimal {MinId}.", nameof(nextLogId));

        Balance = balance;
        NextPlanId = nextPlanId;
        NextLogId = nextLogId;
    }

    // menambah saldo, nominal 0 adalah no-op (dipakai saat DeletePlan dengan refund 0),
    // nominal negatif ditolak, overflow menjadi OverflowException
    public void TopUp(long amount)
    {
        if (amount < 0)
            throw new ArgumentException("Nominal topup tidak boleh negatif.", nameof(amount));
        Balance = checked(Balance + amount);
    }

    // mengurangi saldo, melempar bila saldo tidak cukup
    public void Deduct(long amount)
    {
        if (amount < 0)
            throw new ArgumentException("Nominal penarikan tidak boleh negatif.", nameof(amount));
        if (amount > Balance)
        {
            var shortage = amount - Balance;
            throw new InvalidOperationException(
                $"Saldo tidak cukup. Saldo {MoneyFormat.Format(Balance)}, dibutuhkan {MoneyFormat.Format(amount)}, " +
                $"kurang {MoneyFormat.Format(shortage)}. Saran: topup {shortage}");
        }
        Balance -= amount; // Aman: 0 <= hasil <= Balance sehingga tidak mungkin overflow.
    }

    public int NewPlanId() => NextPlanId++;
    public int NewLogId() => NextLogId++;
}