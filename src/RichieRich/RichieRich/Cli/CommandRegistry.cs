namespace RichieRich.Cli;
// menyimpan daftar perintah CLI terpusat untuk routing (Dispatch), bantuan (help), dan info format (Usage).
public class CommandRegistry
{
    private readonly List<Command> commands = new();

    public IReadOnlyList<Command> Commands => commands;

    public void Register(Command command) => commands.Add(command);

    //mencari daftar perintah
    public Command? Find(string name) =>
        commands.FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    //menjalankan perintah sesuai nama, jika tidak ada maka di beri info help
    public void Dispatch(string name, string[] args)
    {
        var command = Find(name)
            ?? throw new ArgumentException($"Perintah '{name}' tidak dikenal. Ketik 'help' untuk daftar perintah.");
        try
        {
            command.Run(args);
        }
        catch (ArgumentException ex)
        {
            throw new ArgumentException($"{ex.Message}\n  Format: {command.Usage}", ex);
        }
    }
}