namespace libCompEmp;

public class Employee
{
    public int Id { get; private set; }
    public string Name { get; set; } = string.Empty;

    public int CompanyId { get; set; }
    public Company? Company { get; set; }

    // Добавлен конструктор только для ID, чтобы избежать дублирования логики
    public Employee(string name, int id, int companyId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя сотрудника не может быть пустым.", nameof(name));

        Name = name.Trim();
        Id = id;
        CompanyId = companyId;
    }

    // Конструктор с компанией — упрощённый, инициализирует только ID компании
    public Employee(string name, int id, Company company)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя сотрудника не может быть пустым.", nameof(name));

        Name = name.Trim();
        Id = id;
        CompanyId = company.Id;
        Company = company;
    }
}
