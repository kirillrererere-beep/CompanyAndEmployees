using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly ApplicationContext _context;
    private readonly Repository _repo;

    public Menu()
    {
        var init = AppContextInitializer.Initialize();
        _context = init.context;
        _repo = init.repo;
    }

    public void Run()
    {
        while (true)
        {
            ClearScreenAndPrintTitle();
            Console.WriteLine("Основное меню:");
            Console.WriteLine("1.  Менеджмент компаний");
            Console.WriteLine("2.  Менеджмент сотрудников");
            Console.WriteLine("3.  Просмотр данных");
            Console.WriteLine("4.  Очистить все данные");
            Console.WriteLine("0.  Выход");
            Console.Write("Выберите пункт: ");

            var choice = ConsoleInput.ReadString("");
            switch (choice)
            {
                case "1": ManageCompanies(); break;
                case "2": ManageEmployees(); break;
                case "3": ViewData(); break;
                case "4": ClearAllData(); break;
                case "0": return;
                default: Console.WriteLine("Неверный выбор. Повторите."); Console.ReadKey(); break;
            }
        }
    }

    private void ManageCompanies()
    {
        while (true)
        {
            ViewUtils.ClearScreen();
            ViewUtils.PrintHeader("Менеджмент компаний");

            var companies = _repo.GetCompanies().ToList();
            Console.WriteLine($"Всего компаний: {companies.Count}");
            if (companies.Any())
            {
                foreach (var c in companies)
                    ViewUtils.PrintCompanyInfo(c);
                ViewUtils.PrintSeparator();
            }

            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Добавить несколько компаний сразу");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Найти компанию по ID");
            Console.WriteLine("6. Получить все компании");
            Console.WriteLine("0. Назад");

            var choice = ConsoleInput.ReadString("Выберите пункт: ");
            switch (choice)
            {
                case "1":
                    AddCompany();
                    break;
                case "2":
                    AddCompaniesBulk();
                    break;
                case "3":
                    UpdateCompany();
                    break;
                case "4":
                    DeleteCompany();
                    break;
                case "5":
                    GetCompanyById();
                    break;
                case "6":
                    ShowAllCompanies();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный выбор.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void ManageEmployees()
    {
        while (true)
        {
            ViewUtils.ClearScreen();
            ViewUtils.PrintHeader("Менеджмент сотрудников");

            var companies = _repo.GetCompanies().ToList();
            Console.WriteLine($"Доступно компаний: {companies.Count}");
            if (!companies.Any())
            {
                Console.WriteLine("⚠️ Сначала добавьте компании!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("1. Добавить сотрудника (указать компанию)");
            Console.WriteLine("2. Добавить сотрудника по ID компании");
            Console.WriteLine("3. Добавить нескольких сотрудников сразу");
            Console.WriteLine("4. Обновить сотрудника");
            Console.WriteLine("5. Удалить сотрудника");
            Console.WriteLine("6. Получить всех сотрудников компании");
            Console.WriteLine("7. Найти сотрудника по ID и company ID");
            Console.WriteLine("0. Назад");

            var choice = ConsoleInput.ReadString("Выберите пункт: ");
            switch (choice)
            {
                case "1":
                    AddEmployeeWithCompany();
                    break;
                case "2":
                    AddEmployeeByCompanyId();
                    break;
                case "3":
                    AddEmployeesBulk();
                    break;
                case "4":
                    UpdateEmployee();
                    break;
                case "5":
                    DeleteEmployee();
                    break;
                case "6":
                    ShowAllEmployees();
                    break;
                case "7":
                    GetEmployeeById();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный выбор.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void ViewData()
    {
        ViewUtils.ClearScreen();
        ViewUtils.PrintHeader("Просмотр данных");

        var companies = _repo.GetCompanies().ToList();
        Console.WriteLine($"Всего компаний: {companies.Count}");
        foreach (var c in companies)
        {
            ViewUtils.PrintCompanyInfo(c);
            var employees = _repo.GetEmployees(c).ToList();
            if (employees.Any())
            {
                foreach (var emp in employees)
                    ViewUtils.PrintEmployeeInfo(emp, c);
            }
        }

        Console.WriteLine("\nНажмите любую клавишу...");
        Console.ReadKey();
    }

    private void ClearAllData()
    {
        ViewUtils.ClearScreen();
        ViewUtils.PrintHeader("Очистка данных");

        if (!ConsoleInput.Confirm("Вы уверены? Все данные будут удалены. (y/n): "))
            return;

        _context.Companies.Clear();
        Console.WriteLine("✅ Данные успешно очищены.");
        Console.ReadKey();
    }

    // --- Методы для компаний ---

    private void AddCompany()
    {
        ViewUtils.PrintHeader("Добавить компанию");
        var name = ConsoleInput.ReadString("Введите название компании: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("❌ Название не может быть пустым.");
            Console.ReadKey();
            return;
        }

        var company = _repo.AddCompany(name);
        if (company != null)
        {
            ViewUtils.PrintMessage($"Компания добавлена: {company.Name}");
            Console.WriteLine($"ID: {company.Id}");
        }
        else
        {
            Console.WriteLine("❌ Не удалось создать компанию.");
        }
        Console.ReadKey();
    }

    private void AddCompaniesBulk()
    {
        ViewUtils.PrintHeader("Добавить несколько компаний");

        Console.Write("Сколько компаний добавить? ");
        var count = int.Parse(Console.ReadLine() ?? "0");
        if (count <= 0)
        {
            Console.WriteLine("❌ Некорректное число.");
            Console.ReadKey();
            return;
        }

        var companies = new List<Company>();
        for (var i = 0; i < count; i++)
        {
            Console.Write($"Название компании #{i + 1}: ");
            var name = ConsoleInput.ReadString("");
            if (!string.IsNullOrWhiteSpace(name))
                companies.Add(new Company(name, i + 1));
        }

        var addedCount = _repo.AddCompanies(companies);
        ViewUtils.PrintMessage($"Добавлено компаний: {addedCount}");
        Console.ReadKey();
    }

    private void UpdateCompany()
    {
        ViewUtils.PrintHeader("Обновить компанию");
        var id = ConsoleInput.ReadInt("Введите ID компании для обновления: ");
        var company = _repo.GetCompany(id);
        if (company == null)
        {
            Console.WriteLine("❌ Компания не найдена.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"Текущее название: {company.Name}");
        var newName = ConsoleInput.ReadString("Новое название (оставьте пустым, чтобы оставить текущим): ");
        if (!string.IsNullOrWhiteSpace(newName))
        {
            company.Name = newName;
            var updated = _repo.UpdateCompany(company);
            ViewUtils.PrintMessage($"Обновлена: {updated?.Name}");
        }
        Console.ReadKey();
    }

    private void DeleteCompany()
    {
        ViewUtils.PrintHeader("Удалить компанию");
        var id = ConsoleInput.ReadInt("Введите ID компании для удаления: ");
        var company = _repo.GetCompany(id);
        if (company == null)
        {
            Console.WriteLine("❌ Компания не найдена.");
            Console.ReadKey();
            return;
        }

        if (!ConsoleInput.Confirm($"Удалить компанию '{company.Name}'? "))
            return;

        _repo.RemoveCompany(company);
        ViewUtils.PrintMessage($"Компания удалена: {company.Name}");
        Console.ReadKey();
    }

    private void GetCompanyById()
    {
        ViewUtils.PrintHeader("Найти компанию по ID");
        var id = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(id);
        if (company == null)
        {
            Console.WriteLine("❌ Компания не найдена.");
        }
        else
        {
            ViewUtils.PrintCompanyInfo(company);
            var employees = _repo.GetEmployees(company).ToList();
            if (employees.Any())
            {
                Console.WriteLine("Сотрудники:");
                foreach (var emp in employees)
                    ViewUtils.PrintEmployeeInfo(emp, company);
            }
        }
        Console.ReadKey();
    }

    private void ShowAllCompanies()
    {
        ViewUtils.PrintHeader("Все компании");
        var companies = _repo.GetCompanies().ToList();
        if (!companies.Any())
        {
            Console.WriteLine("Нет компаний.");
        }
        else
        {
            foreach (var c in companies)
                ViewUtils.PrintCompanyInfo(c);
        }
        Console.ReadKey();
    }

    // --- Методы для сотрудников ---

    private void AddEmployeeWithCompany()
    {
        ViewUtils.PrintHeader("Добавить сотрудника");

        var companies = _repo.GetCompanies().ToList();
        if (!companies.Any())
        {
            Console.WriteLine("❌ Сначала добавьте компании.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("Доступные компании:");
        foreach (var c in companies)
            ViewUtils.PrintCompanyInfo(c);

        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company == null)
        {
            Console.WriteLine("❌ Компания не найдена.");
            Console.ReadKey();
            return;
        }

        var name = ConsoleInput.ReadString("Имя сотрудника: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("❌ Имя не может быть пустым.");
            Console.ReadKey();
            return;
        }

        var employee = _repo.AddEmployee(name, company);
        if (employee != null)
        {
            ViewUtils.PrintMessage($"Сотрудник добавлен: {employee.Name}");
            Console.WriteLine($"ID: {employee.Id}, Компания: {company.Name}");
        }
        else
        {
            Console.WriteLine("❌ Не удалось создать сотрудника.");
        }
        Console.ReadKey();
    }

    private void AddEmployeeByCompanyId()
    {
        ViewUtils.PrintHeader("Добавить сотрудника по ID компании");

        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company == null)
        {
            Console.WriteLine("❌ Компания не найдена.");
            Console.ReadKey();
            return;
        }

        var name = ConsoleInput.ReadString("Имя сотрудника: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("❌ Имя не может быть пустым.");
            Console.ReadKey();
            return;
        }

        var employee = _repo.AddEmployee(name, companyId);
        if (employee != null)
        {
            ViewUtils.PrintMessage($"Сотрудник добавлен: {employee.Name}");
            Console.WriteLine($"ID: {employee.Id}, Компания: {company.Name}");
        }
        else
        {
            Console.WriteLine("❌ Не удалось создать сотрудника.");
        }
        Console.ReadKey();
    }

    private void AddEmployeesBulk()
    {
        ViewUtils.PrintHeader("Добавить нескольких сотрудников");

        var companies = _repo.GetCompanies().ToList();
        if (!companies.Any())
        {
            Console.WriteLine("❌ Сначала добавьте компании.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("Доступные компании:");
        foreach (var c in companies)
            ViewUtils.PrintCompanyInfo(c);

        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company == null)
        {
            Console.WriteLine("❌ Компания не найдена.");
            Console.ReadKey();
            return;
        }

        Console.Write("Сколько сотрудников добавить? ");
        var count = int.Parse(Console.ReadLine() ?? "0");
        if (count <= 0)
        {
            Console.WriteLine("Некорректное число.");
            Console.ReadKey();
            return;
        }

        var employees = new List<Employee>();
        for (var i = 0; i < count; i++)
        {
            Console.Write($"Имя сотрудника #{i + 1}: ");
            var name = ConsoleInput.ReadString("");
            if (!string.IsNullOrWhiteSpace(name))
                employees.Add(new Employee(name, i + 1, company));
        }

        var addedCount = _repo.AddEmployees(employees, company);
        ViewUtils.PrintMessage($"Добавлено сотрудников: {addedCount}");
        Console.ReadKey();
    }

    private void UpdateEmployee()
    {
        ViewUtils.PrintHeader("Обновить сотрудника");

        var companies = _repo.GetCompanies().ToList();
        if (!companies.Any())
        {
            Console.WriteLine("❌ Сначала добавьте компании.");
            Console.ReadKey();
            return;
        }

        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company == null)
        {
            Console.WriteLine("❌ Компания не найдена.");
            Console.ReadKey();
            return;
        }

        var employees = _repo.GetEmployees(company).ToList();
        if (!employees.Any())
        {
            Console.WriteLine("В компании нет сотрудников.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"Сотрудники в '{company.Name}':");
        foreach (var emp in employees)
            ViewUtils.PrintEmployeeInfo(emp, company);

        var empId = ConsoleInput.ReadInt("ID сотрудника для обновления: ");
        var employee = employees.FirstOrDefault(e => e.Id == empId);
        if (employee == null)
        {
            Console.WriteLine("❌ Сотрудник не найден.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"Текущее имя: {employee.Name}");
        var newName = ConsoleInput.ReadString("Новое имя: ");
        if (!string.IsNullOrWhiteSpace(newName))
        {
            employee.Name = newName;
            var updated = _repo.UpdateEmployee(employee, company);
            ViewUtils.PrintMessage($"Обновлен: {updated?.Name ?? "неизвестно"}");
        }
        Console.ReadKey();
    }

    private void DeleteEmployee()
    {
        ViewUtils.PrintHeader("Удалить сотрудника");

        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company == null)
        {
            Console.WriteLine("❌ Компания не найдена.");
            Console.ReadKey();
            return;
        }

        var employees = _repo.GetEmployees(company).ToList();
        if (!employees.Any())
        {
            Console.WriteLine("В компании нет сотрудников.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"Сотрудники в '{company.Name}':");
        foreach (var emp in employees)
            ViewUtils.PrintEmployeeInfo(emp, company);

        var empId = ConsoleInput.ReadInt("ID сотрудника для удаления: ");
        var employee = employees.FirstOrDefault(e => e.Id == empId);
        if (employee == null)
        {
            Console.WriteLine("❌ Сотрудник не найден.");
            Console.ReadKey();
            return;
        }

        if (!ConsoleInput.Confirm($"Удалить '{employee.Name}'? "))
            return;

        _repo.RemoveEmployee(employee, company);
        ViewUtils.PrintMessage($"Сотрудник удалён: {employee.Name}");
        Console.ReadKey();
    }

    private void ShowAllEmployees()
    {
        ViewUtils.PrintHeader("Все сотрудники компании");

        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company == null)
        {
            Console.WriteLine("❌ Компания не найдена.");
            Console.ReadKey();
            return;
        }

        var employees = _repo.GetEmployees(company).ToList();
        Console.WriteLine($"Сотрудники в '{company.Name}':");
        if (!employees.Any())
        {
            Console.WriteLine("Нет сотрудников.");
        }
        else
        {
            foreach (var emp in employees)
                ViewUtils.PrintEmployeeInfo(emp, company);
        }
        Console.ReadKey();
    }

    private void GetEmployeeById()
    {
        ViewUtils.PrintHeader("Поиск сотрудника");

        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var employeeId = ConsoleInput.ReadInt("ID сотрудника: ");

        var employee = _repo.GetEmployee(employeeId, companyId);
        if (employee == null)
        {
            Console.WriteLine("❌ Сотрудник не найден.");
        }
        else
        {
            var company = _repo.GetCompany(companyId);
            ViewUtils.PrintEmployeeInfo(employee, company);
        }
        Console.ReadKey();
    }

    private void ClearScreenAndPrintTitle()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════╗");
        Console.WriteLine("║  Консольный менеджер компаний и сотрудников  ║");
        Console.WriteLine("╚══════════════════════════════════════════════╝");
    }
}
