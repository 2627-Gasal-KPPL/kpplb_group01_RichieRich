namespace RichieRich.Cli;

public sealed class Command
{
    public string Name { get; }
    public string Usage { get; }
    public string Description { get; }
    public string Example { get; }
    public int MinArgs { get; }
    public int MaxArgs { get; }

    //handler saat jumlah argumennya memenuhi batas
    private readonly Action<string[]> handler;

    public Command(string name, string usage, string description, string example,
        int minArgs, int maxArgs, Action<string[]> handler)
    {
        Name = name;
        Usage = usage;
        Description = description;
        Example = example;
        MinArgs = minArgs;
        MaxArgs = maxArgs;
        this.handler = handler;
    }

    //memvalidasi jumlah arugmen terlebih dahulu
    public void Run(string[] args)
    {
        if (args.Length < MinArgs || args.Length > MaxArgs)
            throw new ArgumentException("Jumlah argumen salah.");
        handler(args);
    }
}