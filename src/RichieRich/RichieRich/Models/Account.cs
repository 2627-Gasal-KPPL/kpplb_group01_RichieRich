using RichieRich.Helpers;

namespace RichieRich.Models;

// dompet utama, saldo dan counter ID berikutnya
public sealed class Account
{
    public long Balance { get; private set; }
    public int NextPlanId { get; private set; }
    public int NextLogId { get; private set; }

    public Account(long balance = 0, int nextPlanId = 1, int nextLogId = 1)
    {
        if (balance < 0)
            throw new ArgumentException("Saldo tidak boleh negatif.", nameof(balance));
        if (nextPlanId < 1)
            throw new ArgumentException("Next plan ID minimal 1.", nameof(nextPlanId));
        if (nextLogId < 1)
            throw new ArgumentException("Next log ID minimal 1.", nameof(nextLogId));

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
        Balance -= amount;   // aman, 0 ≤ hasil ≤ Balance, tidak mungkin overflow
    }

    public int NewPlanId() => NextPlanId++;
    public int NewLogId() => NextLogId++;
}