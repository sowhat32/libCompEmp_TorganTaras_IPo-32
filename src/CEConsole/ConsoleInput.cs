namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        int result;
        while (!int.TryParse(Console.ReadLine(), out result))
        {
            Console.WriteLine("Введите целое число.");
            Console.Write(prompt);
        }
        return result;
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? null : input;
    }

    public static bool Confirm(string prompt = "Подтвердите действие (y/n): ")
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (input is "y" or "yes" or "да" or "д") return true;
            if (input is "n" or "no" or "нет" or "н") return false;
            Console.WriteLine("Введите y/n (да/нет).");
        }
    }
}