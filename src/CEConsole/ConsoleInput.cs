namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var result))
                return result;
            Console.WriteLine("❌ Некорректный ввод. Введите число.");
        }
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim();
    }

    public static bool Confirm(string prompt = "Продолжить? (y/n): ")
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim().ToLower();
            if (input == "y" || input == "yes" || input == "д" || input == "да")
                return true;
            if (input == "n" || input == "no" || input == "н" || input == "нет")
                return false;
            Console.WriteLine("Введите 'y' для да или 'n' для нет.");
        }
    }
}
