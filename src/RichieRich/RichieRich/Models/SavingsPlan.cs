using RichieRich.Helpers;
using RichieRich.Models.Categories;

namespace RichieRich.Models;

// rencana tabungan ber-target dengan jadwal setoran rutin
public sealed class SavingsPlan
{
    public int Id { get; }
    public string Name { get; }
    public SavingsCategory Category { get; }
    public long TargetAmount { get; private set; }
    public long RoutineAmount { get; private set; }
    public long CurrentAmount { get; private set; }
    public Frequency Frequency { get; private set; }
    public DateTime CreatedDate { get; }
    public DateTime? DeletedDate { get; private set; }

    public bool IsDeleted  => DeletedDate.HasValue;
    public bool IsAchieved => !IsDeleted && CurrentAmount >= TargetAmount;
    public bool IsActive   => !IsDeleted && CurrentAmount < TargetAmount;
    public string Status   => IsDeleted ? "Dihapus" : IsAchieved ? "Tercapai" : "Aktif";

    public long RemainingTarget   => TargetAmount - CurrentAmount;
    public long NextDepositAmount => Math.Min(RoutineAmount, RemainingTarget);
    public int ProgressPercent =>
        TargetAmount == 0 ? 0 : (int)((decimal)CurrentAmount * 100 / TargetAmount);

    public SavingsPlan(int id, string name, SavingsCategory category,
                       long targetAmount, long routineAmount, Frequency frequency,
                       DateTime createdDate, long currentAmount = 0, DateTime? deletedDate = null)
    {
        if (string.IsNullOrEmpty(name) || !name.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-'))
            throw new ArgumentException(
                $"Nama '{name}' tidak valid. Gunakan huruf, angka, '_' atau '-' tanpa spasi.", nameof(name));
        if (targetAmount <= 0)
            throw new ArgumentException("Target harus lebih dari 0.", nameof(targetAmount));
        if (routineAmount <= 0)
            throw new ArgumentException("Setor rutin harus lebih dari 0.", nameof(routineAmount));
        if (routineAmount > targetAmount)
            throw new ArgumentException("Setor rutin tidak boleh melebihi target.", nameof(routineAmount));
        if (currentAmount < 0 || currentAmount > targetAmount)
            throw new ArgumentException("Dana terkumpul harus di antara 0 dan target.", nameof(currentAmount));

        Id = id;
        Name = name;
        Category = category;
        TargetAmount = targetAmount;
        RoutineAmount = routineAmount;
        CurrentAmount = currentAmount;
        Frequency = frequency;
        CreatedDate = createdDate.Date;
        DeletedDate = deletedDate?.Date;
    }

    // tambah dana terkumpul, memvalidasi status dan batas sisa target,
    // sehingga caller tidak bisa secara tidak sengaja melampaui target
    public void Deposit(long amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Nominal setor harus positif.", nameof(amount));
        if (IsDeleted)
            throw new InvalidOperationException($"Rencana '{Name}' berstatus Dihapus, tidak bisa disetor.");
        if (IsAchieved)
            throw new InvalidOperationException($"Rencana '{Name}' sudah Tercapai, target telah terpenuhi.");
        if (amount > RemainingTarget)
            throw new ArgumentException(
                $"Nominal setor {MoneyFormat.Format(amount)} melebihi sisa target {MoneyFormat.Format(RemainingTarget)}.",
                nameof(amount));

        CurrentAmount = checked(CurrentAmount + amount);
    }

    public void SetTarget(long target)
    {
        if (target <= 0)
            throw new ArgumentException("Target harus lebih dari 0.", nameof(target));
        if (target < CurrentAmount)
            throw new ArgumentException(
                $"Target tidak boleh lebih kecil dari dana terkumpul ({MoneyFormat.Format(CurrentAmount)}).",
                nameof(target));
        if (target < RoutineAmount)
            throw new ArgumentException(
                $"Target tidak boleh lebih kecil dari setor rutin ({MoneyFormat.Format(RoutineAmount)}). " +
                $"Ubah setor rutin lebih dulu, edit {Name} rutin <nominal>.", nameof(target));

        TargetAmount = target;
    }

    public void SetRoutine(long routine)
    {
        if (routine <= 0)
            throw new ArgumentException("Setor rutin harus lebih dari 0.", nameof(routine));
        if (routine > TargetAmount)
            throw new ArgumentException(
                $"Setor rutin tidak boleh melebihi target ({MoneyFormat.Format(TargetAmount)}).", nameof(routine));

        RoutineAmount = routine;
    }

    public void SetFrequency(Frequency frequency) => Frequency = frequency;

    public void MarkDeleted(DateTime date) => DeletedDate = date.Date;

    // jatuh tempo berikutnya, pakai tanggal setoran terakhir atau created_date
    public DateTime NextDue(DateTime? lastDepositDate) =>
        Frequency.NextDue(lastDepositDate ?? CreatedDate);

    // jumlah hari keterlambatan, 0 bila belum jatuh tempo atau bukan Aktif
    public int DaysOverdue(DateTime? lastDepositDate, DateTime today) =>
        IsActive ? Math.Max(0, (today.Date - NextDue(lastDepositDate).Date).Days) : 0;
}