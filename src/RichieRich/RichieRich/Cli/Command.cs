namespace RichieRich.Cli;

public sealed record Command(string Name, string Usage, string Description, string Example,
    int MinArgs, int MaxArgs, Action<string[]> Handler)
{
    public void Run(string[] args)
    {
        if (args.Length < MinArgs || args.Length > MaxArgs)
            throw new ArgumentException("Jumlah argumen salah.");
        Handler(args);
    }
}