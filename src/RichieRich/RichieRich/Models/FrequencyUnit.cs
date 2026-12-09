namespace RichieRich.Models;

// satuan interval frekuensi setoran
public enum FrequencyUnit
{
    Hari,
    Minggu,
    Bulan,
    Tahun
}

public static class FrequencyUnitExtensions
{
    // kode huruf kecil untuk penyimpanan CSV
    public static string ToCode(this FrequencyUnit unit) => unit.ToString().ToLowerInvariant();

    // parsing case-insensitive tanpa refleksi, false jika tidak dikenali
    public static bool TryParse(string? text, out FrequencyUnit unit)
    {
        switch (text?.Trim().ToLowerInvariant())
        {
            case "hari":   unit = FrequencyUnit.Hari;   return true;
            case "minggu": unit = FrequencyUnit.Minggu; return true;
            case "bulan":  unit = FrequencyUnit.Bulan;  return true;
            case "tahun":  unit = FrequencyUnit.Tahun;  return true;
            default:       unit = default;              return false;
        }
    }
}