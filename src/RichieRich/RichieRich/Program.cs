using System.Globalization;
using RichieRich.Cli;
using RichieRich.Services;

namespace RichieRich;

internal static class Program
{
    private static int Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        try
        {
            var storage = new CsvStorageService(Directory.GetCurrentDirectory());
            var manager = new SavingsManager(storage);
            new CliApp(manager).Run();
            return 0;
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException)
        {
            Console.WriteLine($"Gagal memuat data: {ex.Message}");
            Console.WriteLine("File tidak diubah. Perbaiki file tersebut lalu jalankan ulang aplikasi.");
            return 1;
        }
    }
}