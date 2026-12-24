using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void ClearScreen()
    {
        Console.Clear();
    }

    public static void PrintHeader(string title)
    {
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine($"  {title}");
        Console.WriteLine("═══════════════════════════════════════");
    }

    public static void PrintCompanyInfo(Company c)
    {
        Console.WriteLine($"[ID: {c.Id}] {c.Name} (сотрудников: {c.Employees.Count})");
    }

    public static void PrintEmployeeInfo(Employee e, Company? company = null)
    {
        var companyName = company?.Name ?? "Неизвестно";
        Console.WriteLine($"   [Emp.ID: {e.Id}] {e.Name} → Компания: [{companyName}]");
    }

    public static void PrintEmployees(IEnumerable<Employee> employees, Company? company = null)
    {
        var list = employees.ToList();
        if (!list.Any())
        {
            Console.WriteLine("  Сотрудников нет.");
            return;
        }
        foreach (var emp in list)
            PrintEmployeeInfo(emp, company);
    }

    public static void PrintSeparator(char symbol = '-', int length = 50)
    {
        Console.WriteLine(new string(symbol, length));
    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine($"ℹ️ {message}");
    }
}
