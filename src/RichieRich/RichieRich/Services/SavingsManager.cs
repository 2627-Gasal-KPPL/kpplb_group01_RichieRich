using System.Globalization;
using RichieRich.Helpers;
using RichieRich.Models;
using RichieRich.Models.Categories;

namespace RichieRich.Services;

// logika bisnis inti, data disimpan otomatis setelah setiap perubahan,
// jika penyimpanan gagal state memori dikembalikan ke isi file terakhir
public sealed class SavingsManager
{
    public sealed record SummaryData(
        long Balance, long TotalFunds,
        int TotalPlans, int ActivePlans, int AchievedPlans, int DeletedPlans,
        int DepositCount, int OverduePlans,
        IReadOnlyList<(SavingsCategory Category, long Amount)> FundsByCategory,
        IReadOnlyList<SavingsPlan> Plans);

    private readonly CsvStorageService storage;
    private Account account;
    private List<SavingsPlan> plans;
    private List<DepositLog> logs;

    public SavingsManager(CsvStorageService storage)
    {
        this.storage = storage;
        (account, plans, logs) = storage.Load();
    }

    public long Balance => account.Balance;
    public string DataDirectory => storage.DataDirectory;
    public bool IsNewData => storage.CreatedNewFiles;

    private static DateTime Today => DateTime.Today;

    public long TopUp(long amount)
    {
        account.TopUp(amount);
        Save();
        return account.Balance;
    }

    public SavingsPlan CreatePlan(string categoryCode, string name, long target, long routine, Frequency frequency)
    {
        var category = SavingsCategory.FromCode(categoryCode);
        if (plans.Any(p => !p.IsDeleted && p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException($"Nama '{name}' sudah dipakai rencana lain. Nama rencana harus unik.");

        // NewPlanId() mengembalikan id saat ini lalu increment, satu call cukup
        var plan = new SavingsPlan(account.NewPlanId(), name, category, target, routine, frequency, Today);
        plans.Add(plan);
        Save();
        return plan;
    }

    public (SavingsPlan Plan, long Amount) DepositToPlan(string name)
    {
        var plan = FindPlan(name);
        if (plan.IsAchieved)
            throw new InvalidOperationException($"Rencana '{plan.Name}' sudah Tercapai, target telah terpenuhi.");

        var amount = plan.NextDepositAmount;
        account.Deduct(amount);
        plan.Deposit(amount);
        logs.Add(new DepositLog(account.NewLogId(), plan.Id, plan.Name, plan.Category.Code,
            DepositType.Setor, amount, Today));
        Save();
        return (plan, amount);
    }

    public (SavingsPlan Plan, string Before, string After) EditPlan(string name, string field, string[] values)
    {
        var plan = FindPlan(name);
        string before, after;
        switch (field.ToLowerInvariant())
        {
            case "target":
                ExpectValues(field, values, 1);
                before = MoneyFormat.Format(plan.TargetAmount);
                plan.SetTarget(MoneyFormat.Parse(values[0]));
                after = MoneyFormat.Format(plan.TargetAmount);
                break;
            case "rutin":
                ExpectValues(field, values, 1);
                before = MoneyFormat.Format(plan.RoutineAmount);
                plan.SetRoutine(MoneyFormat.Parse(values[0]));
                after = MoneyFormat.Format(plan.RoutineAmount);
                break;
            case "frekuensi":
                ExpectValues(field, values, 2);
                before = plan.Frequency.ToString();
                plan.SetFrequency(Frequency.Parse(values[0], values[1]));
                after = plan.Frequency.ToString();
                break;
            default:
                throw new ArgumentException($"Bidang '{field}' tidak dikenal. Pilihan, target, rutin, frekuensi.");
        }
        Save();
        return (plan, before, after);
    }

    public List<SavingsPlan> GetPlans(bool all) =>
        plans.Where(p => all || p.IsActive).ToList();

    public List<SavingsPlan> SearchPlans(string keyword) =>
        plans.Where(p => !p.IsDeleted
                      && (p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                          || p.Category.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
             .ToList();

    public SavingsPlan FindPlan(string name)
    {
        var plan = plans.FirstOrDefault(p => !p.IsDeleted && p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (plan is not null) return plan;

        var message = $"Rencana '{name}' tidak terdaftar.";
        var similar = SearchPlans(name);
        if (similar.Count > 0)
            message += $" Mungkin maksud Anda, {string.Join(", ", similar.Select(p => p.Name))}.";
        throw new KeyNotFoundException(message);
    }

    public long DeletePlan(string name)
    {
        var plan = FindPlan(name);
        var refund = plan.CurrentAmount;

        account.TopUp(refund);   // TopUp(0) aman, no-op
        plan.MarkDeleted(Today);
        if (refund > 0)
            logs.Add(new DepositLog(account.NewLogId(), plan.Id, plan.Name, plan.Category.Code,
                DepositType.Refund, refund, Today));
        Save();
        return refund;
    }

    public DateTime GetNextDue(SavingsPlan plan) => plan.NextDue(LastDepositDate(plan));

    public int GetDaysOverdue(SavingsPlan plan) => plan.DaysOverdue(LastDepositDate(plan), Today);

    public SummaryData GetSummary()
    {
        var live = plans.Where(p => !p.IsDeleted).ToList();
        var fundsByCategory = SavingsCategory.All
            .Select(c => (Category: c, Amount: live.Where(p => p.Category == c).Sum(p => p.CurrentAmount)))
            .ToList();

        return new SummaryData(
            Balance:       account.Balance,
            TotalFunds:    live.Sum(p => p.CurrentAmount),
            TotalPlans:    plans.Count,
            ActivePlans:   plans.Count(p => p.IsActive),
            AchievedPlans: plans.Count(p => p.IsAchieved),
            DeletedPlans:  plans.Count(p => p.IsDeleted),
            DepositCount:  logs.Count(l => l.Type == DepositType.Setor),
            OverduePlans:  live.Count(p => GetDaysOverdue(p) > 0),
            FundsByCategory: fundsByCategory,
            Plans:         live);
    }

    public string ExportDeposits(string scope)
    {
        var (selected, fileName) = SelectExportScope(scope);
        if (selected.Count == 0)
            throw new InvalidOperationException("Tidak ada riwayat pada cakupan tersebut. File ekspor tidak dibuat.");
        return storage.WriteExport(fileName, selected);
    }

    // pisahkan pemilihan scope dari validasi kosong, biar masing-masing satu tanggung jawab
    private (IReadOnlyList<DepositLog> Selected, string FileName) SelectExportScope(string scope)
    {
        if (scope.Equals("all", StringComparison.OrdinalIgnoreCase))
            return (logs, "export_all.csv");

        if (!DateTime.TryParseExact(scope, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var month))
            throw new ArgumentException($"Format bulan '{scope}' tidak valid. Gunakan YYYY-MM, contoh, 2026-12.");

        var fileName = FormattableString.Invariant($"report_{month:yyyy}_{month:MM}.csv");
        var selected = logs.Where(l => l.DepositDate.Year == month.Year && l.DepositDate.Month == month.Month).ToList();
        return (selected, fileName);
    }

    // Max pada IEnumerable<DateTime?> mengembalikan null untuk sequence kosong,
    // sehingga rencana tanpa setoran jatuh ke created_date di SavingsPlan.NextDue
    private DateTime? LastDepositDate(SavingsPlan plan) =>
        logs.Where(l => l.PlanId == plan.Id && l.Type == DepositType.Setor)
            .MaxBy(l => l.DepositDate)?.DepositDate;

    private static void ExpectValues(string field, string[] values, int count)
    {
        if (values.Length != count)
            throw new ArgumentException($"Jumlah nilai untuk bidang '{field}' salah, seharusnya {count}.");
    }

    // jika penyimpanan gagal, state memori dikembalikan ke isi file terakhir
    private void Save()
    {
        try
        {
            storage.Save(account, plans, logs);
        }
        catch
        {
            (account, plans, logs) = storage.Load();
            throw;
        }
    }
}