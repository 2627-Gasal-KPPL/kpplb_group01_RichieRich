namespace RichieRich.Models.Categories;

public sealed class DepositoCategory : SavingsCategory
{
    public override string Code => "deposito";
    public override string DisplayName => "Deposito";
    public override string Description => "Simpanan berjangka di bank.";
}