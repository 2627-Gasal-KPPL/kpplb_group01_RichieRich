using RichieRich.Helpers;
using RichieRich.Models;
using RichieRich.Models.Categories;
using RichieRich.Services;

namespace RichieRich.Cli;

public class CliApp
{
    private const string DateFormat = "yyyy-MM-dd";
    private const int PlanRequiredArgs = 4;      // kategori, nama_unik, target, nominal_rutin
    private const int PlanFrequencyArgs = 2;     // <n> <satuan>
    private const int ProgressBarWidth = 10;
    private const int ColumnGap = 2;

    private readonly SavingsManager manager;
    private readonly CommandRegistry registry = new();
    private bool running = true;

    //menginisialisasi aplikasi CLI dan mendaftarkan seluruh perintah yang tersedia
    public CliApp(SavingsManager manager)
    {
        this.manager = manager;
        RegisterCommands();
    }

    public void Run()
    {
        Console.WriteLine($"Data: {manager.DataDirectory}");
        if (manager.IsNewData)
            Console.WriteLine("File data baru dibuat.");
        Console.WriteLine("Selamat datang di RichieRich. Ketik 'help' untuk daftar perintah.");

        while (running)
        {
            Console.Write("> ");
            var line = Console.ReadLine();
            if (line == null)
            {
                Console.WriteLine();
                ExitApp([]);
                break;
            }
            Execute(line);
        }
    }

    private void Execute(string line)
    {
        var tokens = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0) return;

        try
        {
            registry.Dispatch(tokens[0], tokens[1..]);
        }
        catch (ArgumentException ex) { Error(ex.Message); }
        catch (FormatException ex) { Error(ex.Message); }
        catch (OverflowException) { Error("Nominal terlalu besar. Operasi dibatalkan, data tidak berubah."); }
        catch (KeyNotFoundException ex) { Error(ex.Message); }
        catch (InvalidOperationException ex) { Error(ex.Message); }
        catch (Exception ex) when (ex is InvalidDataException or IOException)
        {
            Error($"Peringatan: {ex.Message} Operasi dibatalkan, data sebelumnya tetap utuh.");
        }
        catch (Exception) { Error("Terjadi kesalahan tak terduga. Silakan coba lagi."); }
    }

    //mendaftarkan seluruh perintah cli beserta metadata format, bantuan, batas argumen, dan handler-nya.
    private void RegisterCommands()
    {
        registry.Register(new Command("topup", "topup <nominal>",
            "Menambah saldo dompet alokasi", "topup 1.000.000", 1, 1, TopUp));
        registry.Register(new Command("plan", "plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]",
            "Membuat rencana tabungan baru (frekuensi bawaan 1 bulan)", "plan emas emas_antam 900000 100000 2 minggu",
            PlanRequiredArgs, PlanRequiredArgs + PlanFrequencyArgs, CreatePlan));
        registry.Register(new Command("deposit", "deposit <nama_unik>",
            "Setor rutin ke rencana (atau sisa target jika lebih kecil)", "deposit emas_antam", 1, 1, DepositPlan));
        registry.Register(new Command("edit", "edit <nama_unik> target|rutin <nominal>  |  edit <nama_unik> frekuensi <n> <satuan>",
            "Mengubah target, setor rutin, atau frekuensi rencana", "edit emas_antam target 1200000", 3, 4, EditPlan));
        registry.Register(new Command("list", "list [all]",
            "Menampilkan rencana Aktif, atau seluruh rencana dengan 'all'", "list all", 0, 1, ListPlans));
        registry.Register(new Command("search", "search <kata_kunci>",
            "Mencari rencana berdasarkan nama atau kategori", "search emas", 1, 1, SearchPlans));
        registry.Register(new Command("delete", "delete <nama_unik>",
            "Menghapus rencana (konfirmasi y/N), dana dikembalikan ke dompet", "delete emas_antam", 1, 1, DeletePlan));
        registry.Register(new Command("summary", "summary",
            "Menampilkan ringkasan saldo, dana, rencana, dan jadwal", "summary", 0, 0, ShowSummary));
        registry.Register(new Command("export", "export all|<YYYY-MM>",
            "Mengekspor riwayat ke CSV (seluruhnya atau satu bulan)", "export 2026-12", 1, 1, ExportHistory));
        registry.Register(new Command("help", "help [command]",
            "Menampilkan daftar perintah atau format satu perintah", "help edit", 0, 1, ShowHelp));
        registry.Register(new Command("exit", "exit",
            "Menyimpan data dan keluar dari aplikasi", "exit", 0, 0, ExitApp));
    }

    //menambah saldo dompet utama berdasarkan nominal yang diparse lalu mencetak saldo terbaru
    private void TopUp(string[] a)
    {
        var amount = MoneyFormat.Parse(a[0]);
        var balance = manager.TopUp(amount);
        Console.WriteLine($"Saldo bertambah {Rp(amount)}. Saldo sekarang: {Rp(balance)}");
    }

    //membuat rencana tabungan baru, menolak frekuensi yang hanya 1 argumen dan memakai Frequency.Default jika tidak diisi.
    private void CreatePlan(string[] a)
    {
        var hasFrequency = a.Length == PlanRequiredArgs + PlanFrequencyArgs;
        if (!hasFrequency && a.Length > PlanRequiredArgs)
            throw new ArgumentException("Frekuensi harus berbentuk <n> <satuan>, contoh: 2 minggu.");

        var frequency = hasFrequency
            ? Frequency.Parse(a[PlanRequiredArgs], a[PlanRequiredArgs + 1])
            : Frequency.Default;
        var plan = manager.CreatePlan(a[0], a[1], MoneyFormat.Parse(a[2]), MoneyFormat.Parse(a[3]), frequency);

        Console.WriteLine($"Rencana dibuat: ID {plan.Id}, '{plan.Name}' ({plan.Category.DisplayName})");
        Console.WriteLine($"  Target {Rp(plan.TargetAmount)} | Setor rutin {Rp(plan.RoutineAmount)} | Frekuensi {plan.Frequency} | Dibuat {plan.CreatedDate.ToString(DateFormat)}");
        Console.WriteLine($"  Jatuh tempo setor pertama: {DueText(plan)}");
    }

    //menyetorkan nominal ke rencana
    private void DepositPlan(string[] a)
    {
        var (plan, amount) = manager.DepositToPlan(a[0]);
        Console.WriteLine($"Setor ke '{plan.Name}': {Rp(amount)}. Saldo dompet: {Rp(manager.Balance)}");
        Console.WriteLine($"  Terkumpul {Rp(plan.CurrentAmount)} dari {Rp(plan.TargetAmount)}  {ProgressBar(plan.ProgressPercent)}");
        Console.WriteLine(plan.IsAchieved
            ? "  Target tercapai! Status rencana: Tercapai."
            : $"  Jatuh tempo setor berikutnya: {DueText(plan)}");
    }

    //mengubah target, nominal rutin, atau frekuensi rencana dan menampilkan nilai sebelum/sesudah perubahan.
    private void EditPlan(string[] a)
    {
        var (plan, before, after) = manager.EditPlan(a[0], a[1], a[2..]);
        Console.WriteLine($"Rencana '{plan.Name}' diubah: {a[1].ToLowerInvariant()} {before} -> {after}");
        Console.WriteLine($"  Status: {plan.Status}. Jatuh tempo: {DueText(plan)}");
    }

    // menampilkan daftar rencana Aktif secara baku atau seluruh rencana jika argumen 'all' diberikan.
    private void ListPlans(string[] a)
    {
        if (a.Length == 1 && !a[0].Equals("all", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"Opsi '{a[0]}' tidak dikenal. Gunakan 'list' atau 'list all'.");

        var all = a.Length == 1;
        var items = manager.GetPlans(all);
        if (items.Count == 0)
        {
            Console.WriteLine(all ? "Belum ada rencana." : "Belum ada rencana Aktif.");
            if (!all && manager.GetPlans(true).Count > 0)
                Console.WriteLine("Ada rencana Tercapai atau Dihapus, gunakan 'list all'.");
            return;
        }
        PrintPlans(items);
    }

    // mencari rencana selain yang dihapus berdasarkan kata kunci pada nama atau kode kategori.
    private void SearchPlans(string[] a)
    {
        var found = manager.SearchPlans(a[0]);
        if (found.Count == 0)
        {
            Console.WriteLine($"Rencana dengan kata kunci '{a[0]}' tidak ditemukan.");
            return;
        }
        PrintPlans(found);
    }

    //meminta konfirmasi y/N sebelum menghapus rencana dan mengembalikan dana terkumpul ke dompet.
    private void DeletePlan(string[] a)
    {
        var plan = manager.FindPlan(a[0]);
        Console.Write($"Hapus '{plan.Name}'? Dana {Rp(plan.CurrentAmount)} dikembalikan ke dompet, riwayat setoran tetap tersimpan. (y/N) ");
        var answer = Console.ReadLine()?.Trim().ToLowerInvariant();
        if (answer is not ("y" or "ya"))
        {
            Console.WriteLine("Penghapusan dibatalkan.");
            return;
        }

        var refund = manager.DeletePlan(plan.Name);
        Console.WriteLine($"Rencana '{plan.Name}' dihapus. Dana {Rp(refund)} dikembalikan. Saldo dompet: {Rp(manager.Balance)}");
    }

    //menampilkan ringkasan metrik utama, rekap dana per kategori, serta tabel progres dan jatuh tempo rencana.
    private void ShowSummary(string[] a)
    {
        var s = manager.GetSummary();
        Console.WriteLine("=== Ringkasan RichieRich ===");
        Console.WriteLine($"Saldo dompet      : {Rp(s.Balance)}");
        Console.WriteLine($"Total dana        : {Rp(s.TotalFunds)}");
        Console.WriteLine($"Jumlah rencana    : {s.TotalPlans} (aktif {s.ActivePlans}, tercapai {s.AchievedPlans}, dihapus {s.DeletedPlans})");
        Console.WriteLine($"Jumlah setoran    : {s.DepositCount}");
        Console.WriteLine($"Rencana terlambat : {s.OverduePlans}");

        Console.WriteLine();
        Console.WriteLine("Dana per kategori:");
        PrintTable(new[] { "Kategori", "Dana" },
            s.FundsByCategory.Select(f => new[] { f.Category.Code, Rp(f.Amount) }).ToList());

        if (s.Plans.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Progres dan jadwal:");
            PrintTable(new[] { "Nama", "Terkumpul / Target", "Progres", "Jatuh tempo" },
                s.Plans.Select(p => new[]
                {
                    p.Name,
                    $"{Rp(p.CurrentAmount)} / {Rp(p.TargetAmount)}",
                    ProgressBar(p.ProgressPercent),
                    DueText(p)
                }).ToList());
        }
    }

    //mengekspor riwayat transaksi ke file CSV melalui manager.
    private void ExportHistory(string[] a)
    {
        var path = manager.ExportDeposits(a[0]);
        Console.WriteLine($"Riwayat diekspor ke {path}");
    }

    //menampilkan detail satu perintah jika nama perintah diberikan, atau daftar seluruh perintah dan aturan input.
    private void ShowHelp(string[] a)
    {
        if (a.Length == 1)
        {
            var command = registry.Find(a[0])
                ?? throw new ArgumentException($"Perintah '{a[0]}' tidak dikenal. Ketik 'help' untuk daftar perintah.");
            Console.WriteLine(command.Usage);
            Console.WriteLine($"  {command.Description}");
            Console.WriteLine($"  Contoh: {command.Example}");
            return;
        }

        PrintTable(new[] { "Perintah", "Fungsi" },
            registry.Commands.Select(c => new[] { c.Usage, c.Description }).ToList());
        Console.WriteLine();
        Console.WriteLine($"Kategori valid : {SavingsCategory.CodeList}");
        Console.WriteLine("Satuan frekuensi: hari, minggu, bulan, tahun");
        Console.WriteLine("Nominal: boleh memakai pemisah . atau _ dan awalan Rp (contoh 1.000.000), tanpa koma.");
    }

    //menghentikan loop utama aplikasi CLI setelah data dipastikan tersimpan.
    private void ExitApp(string[] a)
    {
        running = false;
        Console.WriteLine("Data sudah tersimpan. Sampai jumpa!");
    }

    //mencetak daftar rencana tabungan dalam bentuk tabel ASCII lengkap dengan progres dan statusnya.
    private void PrintPlans(List<SavingsPlan> plans) =>
        PrintTable(
            new[] { "ID", "Nama", "Kategori", "Rutin", "Frekuensi", "Jatuh tempo", "Terkumpul", "Target", "Progres", "Status" },
            plans.Select(p => new[]
            {
                p.Id.ToString(), p.Name, p.Category.Code, Rp(p.RoutineAmount), p.Frequency.ToString(),
                DueText(p), Rp(p.CurrentAmount), Rp(p.TargetAmount), ProgressBar(p.ProgressPercent), StatusText(p)
            }).ToList());

    //menyusun teks jatuh tempo; mengembalikan '-' jika tidak aktif dan menandai 'TERLAMBAT' jika melewati tenggat.
    private string DueText(SavingsPlan plan)
    {
        if (!plan.IsActive) return "-";
        var text = manager.GetNextDue(plan).ToString(DateFormat);
        var overdue = manager.GetDaysOverdue(plan);
        return overdue > 0 ? $"{text} TERLAMBAT {overdue} hari" : text;
    }

    //memformat status rencana
    private static string StatusText(SavingsPlan plan) =>
        plan.IsDeleted
            ? $"Dihapus {plan.DeletedDate!.Value.ToString(DateFormat)}, dikembalikan {Rp(plan.CurrentAmount)}"
            : plan.Status;

    //membuat progress bar ASCII sebanyak ProgressBarWidth blok beserta persentase numeriknya.
    private static string ProgressBar(int percent)
    {
        var filled = percent * ProgressBarWidth / 100;
        return $"[{new string('#', filled)}{new string('-', ProgressBarWidth - filled)}] {percent}%";
    }

    private static string Rp(long amount) => MoneyFormat.Format(amount);

    private static void Error(string message) => Console.WriteLine($"[!] {message}");

    //merender tabel teks rata kolom dengan garis pemisah ASCII berdasarkan lebar terpanjang tiap kolom.
    private static void PrintTable(string[] headers, List<string[]> rows)
    {
        var widths = headers
            .Select((h, i) => Math.Max(h.Length, rows.Count == 0 ? 0 : rows.Max(r => r[i].Length)))
            .ToArray();
        var gap = new string(' ', ColumnGap);

        string Line(string[] cells) =>
            string.Join(gap, cells.Select((c, i) => c.PadRight(widths[i]))).TrimEnd();

        Console.WriteLine(Line(headers));
        Console.WriteLine(new string('-', widths.Sum() + ColumnGap * (widths.Length - 1)));
        foreach (var row in rows)
            Console.WriteLine(Line(row));
    }
}