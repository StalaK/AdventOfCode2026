namespace AdventOfCode2026;

public static class Program
{
    public static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("No day entered. Please use: dotnet run -- <day>");
            return;
        }

        var dayType = typeof(Program).Assembly
            .GetTypes()
            .FirstOrDefault(type => type.Name == $"Day{args[0]}" &&
                type.GetMethod("Run", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static) is not null);

        if (dayType is null)
        {
            Console.WriteLine($"Unknown day: {args[0]}");
            return;
        }

        var runMethod = dayType.GetMethod("Run", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        runMethod!.Invoke(null, null);
    }
}
