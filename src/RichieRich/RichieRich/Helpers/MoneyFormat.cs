using System.Globalization;
using System.Text;

namespace RichieRich.Helpers;

// parsing nominal (menolak koma dan overflow) dan format Rp1.000.000 secara manual,
// tanpa bergantung pada ICU, sehingga hasil konsisten di semua OS
public static class MoneyFormat
{
    private const string InvalidNominalMessage =
        "Nominal harus bilangan bulat positif. Contoh: 1.000.000, 1_000_000, atau Rp1000000.";
    private const string CommaMessage =
        "Nominal tidak boleh memakai koma. Contoh: 1.000.000, 1_000_000, atau Rp1000000.";
    private const string OverflowMessage = "Nominal terlalu besar.";

    // parse nominal, membuang pemisah . dan _ serta awalan Rp,
    // menolak koma (ambigu dengan desimal) dan nilai di luar jangkauan long
    public static long Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new FormatException(InvalidNominalMessage);

        var span = text.AsSpan().Trim();

        // buang awalan Rp case-insensitive, tanpa ICU lookup
        if (span.Length >= 2 && (span[0] is 'R' or 'r') && (span[1] is 'p' or 'P'))
            span = span[2..];

        if (span.IndexOf(',') >= 0)
            throw new FormatException(CommaMessage);

        long value = 0;
        bool hasDigit = false;

        // satu pass, sekaligus validasi karakter dan deteksi overflow
        foreach (var c in span)
        {
            if (c is '.' or '_') continue;
            if (!char.IsAsciiDigit(c))
                throw new FormatException(InvalidNominalMessage);

            var digit = c - '0';
            if (value > (long.MaxValue - digit) / 10)
                throw new OverflowException(OverflowMessage);

            value = value * 10 + digit;
            hasDigit = true;
        }

        if (!hasDigit)
            throw new FormatException(InvalidNominalMessage);
        if (value <= 0)
            throw new ArgumentException("Nominal harus lebih dari 0.");

        return value;
    }

    // format ke Rp1.000.000 dengan pemisah titik manual, tidak bergantung pada ICU
    public static string Format(long amount)
    {
        var text = amount.ToString(CultureInfo.InvariantCulture);
        var negative = text[0] == '-';
        var digits = negative ? text.AsSpan(1) : text.AsSpan();
        var separatorCount = (digits.Length - 1) / 3;

        var sb = new StringBuilder(2 + digits.Length + separatorCount + (negative ? 1 : 0));
        if (negative) sb.Append('-');
        sb.Append("Rp");

        for (int i = 0; i < digits.Length; i++)
        {
            if (i > 0 && (digits.Length - i) % 3 == 0) sb.Append('.');
            sb.Append(digits[i]);
        }
        return sb.ToString();
    }
}