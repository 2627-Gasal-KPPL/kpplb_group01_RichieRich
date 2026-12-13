using System.Globalization;

namespace RichieRich.Models;

// value object jadwal (interval 1–999 + satuan)
public sealed class Frequency
{
    public const int MinInterval = 1;
    public const int MaxInterval = 999;
    private const string UnitList = "hari, minggu, bulan, tahun";

    public static readonly Frequency Default = new(1, FrequencyUnit.Bulan);

    public int Interval { get; }
    public FrequencyUnit Unit { get; }
    public string UnitName => Unit.ToCode();

    public Frequency(int interval, FrequencyUnit unit)
    {
        if (interval < MinInterval || interval > MaxInterval)
            throw new ArgumentException(
                $"Interval frekuensi harus bilangan bulat {MinInterval}-{MaxInterval}. Satuan yang diizinkan: {UnitList}.", nameof(interval));
        Interval = interval;
        Unit = unit;
    }

    // parse dari pasangan teks interval + satuan
    public static Frequency Parse(string interval, string unit)
    {
        if (!int.TryParse(interval, NumberStyles.None, CultureInfo.InvariantCulture, out var n))
            throw new FormatException(
                $"Interval frekuensi harus bilangan bulat {MinInterval}-{MaxInterval}, contoh: 2 minggu.");
        return new Frequency(n, ParseUnit(unit));
    }

    public static FrequencyUnit ParseUnit(string text) =>
        FrequencyUnitExtensions.TryParse(text, out var unit) ? unit :
        throw new ArgumentException(
            $"Satuan '{text}' tidak valid. Satuan yang diizinkan: {UnitList}.");

    // jatuh tempo berikutnya dari tanggal acuan (tanggal saja)
    public DateTime NextDue(DateTime anchor)
    {
        var start = anchor.Date;
        return Unit switch
        {
            FrequencyUnit.Hari   => start.AddDays(Interval),
            FrequencyUnit.Minggu => start.AddDays(Interval * 7),
            FrequencyUnit.Bulan  => start.AddMonths(Interval),
            FrequencyUnit.Tahun  => start.AddYears(Interval),
            _ => throw new InvalidOperationException($"Satuan frekuensi tidak dikenal: {Unit}.")
        };
    }

    public override string ToString() => $"{Interval} {UnitName}";
}