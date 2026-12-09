using System.Globalization;
using RichieRich.Models;
using RichieRich.Models.Categories;

namespace RichieRich.Services;

// membaca dan menulis tiga file CSV secara atomik, membuat file default,
// menolak file rusak tanpa menimpanya, dan menulis file ekspor
public sealed class CsvStorageService
{
    private const string AccountHeader = "balance,next_plan_id,next_log_id";
    private const string PlansHeader   = "id,name,category,target_amount,routine_amount,current_amount,freq_interval,freq_unit,created_date,status,deleted_date";
    private const string LogsHeader    = "id,plan_id,plan_name,category,type,amount,deposit_date";
    private const string DateFormat    = "yyyy-MM-dd";
    private const int AccountColumns   = 3;
    private const int PlansColumns     = 11;
    private const int LogsColumns      = 7;

    private readonly string accountPath;
    private readonly string plansPath;
    private readonly string logsPath;

    public string DataDirectory { get; }
    public bool CreatedNewFiles { get; private set; }

    public CsvStorageService(string dataDirectory)
    {
        DataDirectory = dataDirectory;
        accountPath = Path.Combine(dataDirectory, "account.csv");
        plansPath = Path.Combine(dataDirectory, "plans.csv");
        logsPath = Path.Combine(dataDirectory, "deposits.csv");
    }

    // muat ketiga file sekaligus, lalu validasi silang antar file
    public (Account Account, List<SavingsPlan> Plans, List<DepositLog> Logs) Load()
    {
        EnsureFiles();

        var accounts = ReadRows(accountPath, AccountHeader, AccountColumns,
            f => new Account(ParseLong(f[0]), ParseInt(f[1]), ParseInt(f[2])));
        if (accounts.Count != 1)
            throw new InvalidDataException("account.csv, harus berisi tepat satu baris data.");

        var plans = ReadRows(plansPath, PlansHeader, PlansColumns, ParsePlan);
        var logs = ReadRows(logsPath, LogsHeader, LogsColumns, ParseLog);
        var account = accounts[0];

        ValidateCrossFile(account, plans, logs);
        return (account, plans, logs);
    }

    // simpan tiga file sekaligus, atomik per file
    public void Save(Account account, IEnumerable<SavingsPlan> plans, IEnumerable<DepositLog> logs)
    {
        Commit(new[]
        {
            (accountPath, new[]
            {
                AccountHeader,
                FormattableString.Invariant($"{account.Balance},{account.NextPlanId},{account.NextLogId}")
            }),
            (plansPath, plans.Select(PlanLine).Prepend(PlansHeader).ToArray()),
            (logsPath,  logs.Select(LogLine).Prepend(LogsHeader).ToArray())
        });
    }

    // tulis file ekspor dengan baris TOTAL_SETOR dan TOTAL_REFUND di akhir
    public string WriteExport(string fileName, IReadOnlyList<DepositLog> logs)
    {
        var path = Path.Combine(DataDirectory, fileName);
        var lines = logs.Select(LogLine).Prepend(LogsHeader).ToList();
        lines.Add(FormattableString.Invariant($"TOTAL_SETOR,,,,,{Total(logs, DepositType.Setor)},"));
        lines.Add(FormattableString.Invariant($"TOTAL_REFUND,,,,,{Total(logs, DepositType.Refund)},"));
        Commit(new[] { (path, lines.ToArray()) });
        return path;
    }

    // validasi silang, next_id harus lebih besar dari id maksimum,
    // dan nama rencana harus unik di antara yang belum dihapus
    private static void ValidateCrossFile(Account account, List<SavingsPlan> plans, List<DepositLog> logs)
    {
        if (plans.Count > 0 && account.NextPlanId <= plans.Max(p => p.Id))
            throw new InvalidDataException("plans.csv, ada ID rencana yang >= next_plan_id pada account.csv.");
        if (logs.Count > 0 && account.NextLogId <= logs.Max(l => l.Id))
            throw new InvalidDataException("deposits.csv, ada ID riwayat yang >= next_log_id pada account.csv.");

        var duplicate = plans
            .Where(p => !p.IsDeleted)
            .GroupBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
            throw new InvalidDataException(
                $"plans.csv, nama rencana '{duplicate.Key}' muncul lebih dari sekali di antara yang belum dihapus.");
    }

    private static long Total(IEnumerable<DepositLog> logs, DepositType type) =>
        logs.Where(l => l.Type == type).Sum(l => l.Amount);

    // buat file default yang belum ada, catat apakah ada file baru dibuat
    private void EnsureFiles()
    {
        var missing = new List<(string Path, string[] Lines)>();
        if (!File.Exists(accountPath)) missing.Add((accountPath, new[] { AccountHeader, "0,1,1" }));
        if (!File.Exists(plansPath))   missing.Add((plansPath,   new[] { PlansHeader }));
        if (!File.Exists(logsPath))    missing.Add((logsPath,    new[] { LogsHeader }));
        if (missing.Count == 0) return;

        Commit(missing);
        CreatedNewFiles = true;
    }

    // tulis semua .tmp lebih dulu, baru pindahkan berurutan,
    // kegagalan di tengah proses tidak meninggalkan file setengah tertulis
    private static void Commit(IReadOnlyList<(string Path, string[] Lines)> files)
    {
        try
        {
            foreach (var (path, lines) in files)
                File.WriteAllLines(path + ".tmp", lines);
            foreach (var (path, _) in files)
                File.Move(path + ".tmp", path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            foreach (var (path, _) in files)
            {
                try { File.Delete(path + ".tmp"); } catch { /* abaikan */ }
            }
            throw new IOException($"Gagal menyimpan data, {ex.Message}", ex);
        }
    }

    // baca file CSV, validasi header dan jumlah kolom,
    // bungkus error parsing dengan nama file dan nomor baris
    private static List<T> ReadRows<T>(string path, string header, int columns, Func<string[], T> parse)
    {
        var name = Path.GetFileName(path);
        var lines = File.ReadAllLines(path);
        if (lines.Length == 0 || lines[0].Trim() != header)
            throw new InvalidDataException($"{name}, header tidak sesuai (seharusnya '{header}').");

        var result = new List<T>(lines.Length - 1);
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            try
            {
                var fields = lines[i].Split(',').Select(s => s.Trim()).ToArray();
                if (fields.Length != columns)
                    throw new FormatException($"jumlah kolom {fields.Length}, seharusnya {columns}");
                result.Add(parse(fields));
            }
            catch (Exception ex) when (ex is FormatException or ArgumentException or OverflowException)
            {
                throw new InvalidDataException($"{name} baris {i + 1}, {ex.Message}", ex);
            }
        }
        return result;
    }

    private static SavingsPlan ParsePlan(string[] f)
    {
        var status = f[9];
        if (status is not ("Aktif" or "Tercapai" or "Dihapus"))
            throw new FormatException($"status '{status}' tidak dikenal");
        DateTime? deleted = f[10].Length == 0 ? null : ParseDate(f[10]);
        if ((status == "Dihapus") != deleted.HasValue)
            throw new FormatException("status 'Dihapus' dan deleted_date harus konsisten");

        return new SavingsPlan(
            ParseInt(f[0]), f[1], SavingsCategory.FromCode(f[2]),
            ParseLong(f[3]), ParseLong(f[4]),
            new Frequency(ParseInt(f[6]), Frequency.ParseUnit(f[7])),
            ParseDate(f[8]), ParseLong(f[5]), deleted);
    }

    private static DepositLog ParseLog(string[] f)
    {
        if (!DepositTypeExtensions.TryParse(f[4], out var type))
            throw new FormatException($"type '{f[4]}' tidak dikenal");
        return new DepositLog(ParseInt(f[0]), ParseInt(f[1]), f[2],
            SavingsCategory.FromCode(f[3]).Code, type, ParseLong(f[5]), ParseDate(f[6]));
    }

    private static string PlanLine(SavingsPlan p) => FormattableString.Invariant(
        $"{p.Id},{p.Name},{p.Category.Code},{p.TargetAmount},{p.RoutineAmount},{p.CurrentAmount},{p.Frequency.Interval},{p.Frequency.UnitName},{Date(p.CreatedDate)},{p.Status},{(p.DeletedDate.HasValue ? Date(p.DeletedDate.Value) : "")}");

    private static string LogLine(DepositLog l) => FormattableString.Invariant(
        $"{l.Id},{l.PlanId},{l.PlanName},{l.Category},{l.Type.ToCode()},{l.Amount},{Date(l.DepositDate)}");

    private static string Date(DateTime d) => d.ToString(DateFormat, CultureInfo.InvariantCulture);

    private static long ParseLong(string s) => long.Parse(s, NumberStyles.None, CultureInfo.InvariantCulture);

    private static int ParseInt(string s) => int.Parse(s, NumberStyles.None, CultureInfo.InvariantCulture);

    private static DateTime ParseDate(string s) =>
        DateTime.ParseExact(s, DateFormat, CultureInfo.InvariantCulture);
}