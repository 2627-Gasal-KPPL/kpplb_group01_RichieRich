namespace RichieRich.Models.Categories;

public abstract class SavingsCategory
{
    //catalog yang berisi seluruh kategori tabungan
    public static readonly IReadOnlyList<SavingsCategory> All = new SavingsCategory[]
    {
        new EmasCategory(), new ObligasiCategory(), new ReksadanaCategory(),
        new DepositoCategory(), new DanaDaruratCategory(), new AgendaLainCategory()
    };

    public abstract string Code { get; }
    public abstract string DisplayName { get; }
    public abstract string Description { get; }

    //menggabungkan seluruh kode katogori dalam 1 list yang sama
    public static string CodeList => string.Join(", ", All.Select(c => c.Code));
    //mencari kategori berdasarkan code dengan mengabaikan huruf besar atau kecil, jika tidak valid bakal di lempar argumentexception
    public static SavingsCategory FromCode(string code) =>
        All.FirstOrDefault(c => c.Code.Equals(code, StringComparison.OrdinalIgnoreCase))
        ?? throw new ArgumentException($"Kategori '{code}' tidak valid. Kategori yang diizinkan: {CodeList}.");
}