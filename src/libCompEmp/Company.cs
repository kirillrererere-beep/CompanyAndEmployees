namespace libCompEmp;

public class Company
{
    public int Id { get; private set; }
    public string Name { get; set; } = string.Empty;
    public List<Employee> Employees { get; set; } = new List<Employee>();

    // Добавлен конструктор только для ID, чтобы избежать дублирования логики
    public Company(string name, int id)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя компании не может быть пустым.", nameof(name));

        Name = name.Trim();
        Id = id;
    }
}
