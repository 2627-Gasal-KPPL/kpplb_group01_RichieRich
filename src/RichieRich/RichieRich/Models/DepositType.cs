namespace RichieRich.Models;

// jenis entri riwayat setoran (SETOR) atau pengembalian (REFUND)
public enum DepositType
{
    Setor,
    Refund
}

public static class DepositTypeExtensions
{
    // kode huruf besar untuk penyimpanan CSV
    public static string ToCode(this DepositType type) => type.ToString().ToUpperInvariant();

    // parsing case-insensitive tanpa refleksi, false jika tidak dikenali
    public static bool TryParse(string? text, out DepositType type)
    {
        switch (text?.Trim().ToUpperInvariant())
        {
            case "SETOR":  type = DepositType.Setor;  return true;
            case "REFUND": type = DepositType.Refund; return true;
            default:       type = default;            return false;
        }
    }
}