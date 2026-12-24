using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_StringAndCompany_NullFactory_ReturnsNull()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        var company = new Company("TechCorp", 1);
        context.Companies.Add(company);

        // Act
        var employee = repo.AddEmployee("John Doe", company);

        // Assert
        Assert.Null(employee);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployee_StringAndCompanyId_ValidFactory_CreatesEmployee()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Other");
        repo.AddCompany("TechCorp");
        var company = context.Companies.Single(c => c.Name == "TechCorp");
        var other = context.Companies.Single(c => c.Name == "Other");

        // Act
        var employee = repo.AddEmployee("John Doe", company.Id);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal("John Doe", employee.Name);
        Assert.Equal(company.Id, employee.CompanyId);
        var saved = Assert.Single(company.Employees);
        Assert.Equal(employee.Id, saved.Id);
        Assert.Equal("John Doe", saved.Name);
        Assert.Empty(other.Employees);
    }

    [Fact]
    public void AddEmployees_ListAndCompany_ReplacesEmployees()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("TechCorp");
        var company = context.Companies.First();
        repo.AddEmployee("Old Employee", company.Id);
        var employees = new List<Employee>
        {
            new Employee("John", 1, company.Id),
            new Employee("Jane", 2, company.Id)
        };

        // Act
        int count = repo.AddEmployees(employees, company);

        // Assert
        Assert.Equal(2, count);
        Assert.Equal(2, company.Employees.Count);
        Assert.Contains(company.Employees, e => e.Id == 1 && e.Name == "John");
        Assert.Contains(company.Employees, e => e.Id == 2 && e.Name == "Jane");
        Assert.All(company.Employees, e => Assert.Equal(company.Id, e.CompanyId));
    }

    [Fact]
    public void UpdateEmployee_Exists_ChangesName()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("TechCorp");
        var company = context.Companies.First();
        repo.AddEmployee("Other", company.Id);
        repo.AddEmployee("Original Name", company.Id);
        int id = company.Employees.Single(e => e.Name == "Original Name").Id;
        var changes = new Employee("Updated Name", id, company.Id);

        // Act
        var updated = repo.UpdateEmployee(changes, company);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal(id, updated.Id);
        Assert.Equal(company.Id, updated.CompanyId);
        Assert.Equal("Updated Name", updated.Name);
        Assert.Equal(2, company.Employees.Count);
        Assert.Equal("Updated Name", company.Employees.Single(e => e.Id == id).Name);
        Assert.Contains(company.Employees, e => e.Name == "Other");
    }

    [Fact]
    public void RemoveEmployee_RemoveExisting_EmployeeCountDecreases()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("TechCorp");
        var company = context.Companies.First();
        repo.AddEmployee("John", company.Id);
        repo.AddEmployee("Jane", company.Id);
        var employee = company.Employees.Single(e => e.Name == "Jane");
        int countBefore = company.Employees.Count;

        // Act
        repo.RemoveEmployee(employee, company);

        // Assert
        Assert.Equal(countBefore - 1, company.Employees.Count);
        Assert.DoesNotContain(company.Employees, e => e.Id == employee.Id);
        Assert.Equal("John", Assert.Single(company.Employees).Name);
    }

    [Fact]
    public void GetEmployees_ReturnsAllEmployees()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("TechCorp");
        var company = context.Companies.First();
        repo.AddEmployee("John", company.Id);
        repo.AddEmployee("Jane", company.Id);

        // Act
        var employees = repo.GetEmployees(company).ToList();

        // Assert
        Assert.Equal(2, employees.Count);
        Assert.Contains(employees, e => e.Name == "John");
        Assert.Contains(employees, e => e.Name == "Jane");
        Assert.All(employees, e => Assert.Equal(company.Id, e.CompanyId));
    }

    [Fact]
    public void GetEmployee_InvalidIds_ReturnsNull()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        var company = new Company("TechCorp", 1);
        company.Employees.Add(new Employee("Zero", 0, company.Id));
        context.Companies.Add(company);

        // Act
        var zeroId = repo.GetEmployee(0, 1);
        var negativeIds = repo.GetEmployee(-5, -1);

        // Assert
        Assert.Null(zeroId);
        Assert.Null(negativeIds);
    }

    [Fact]
    public void GetEmployee_ValidIds_ReturnsEmployee()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("TechCorp");
        var company = context.Companies.First();
        repo.AddEmployee("Jane", company.Id);
        repo.AddEmployee("John Doe", company.Id);
        int id = company.Employees.Single(e => e.Name == "John Doe").Id;

        // Act
        var found = repo.GetEmployee(id, company.Id);

        // Assert
        Assert.NotNull(found);
        Assert.Equal(id, found.Id);
        Assert.Equal("John Doe", found.Name);
        Assert.Equal(company.Id, found.CompanyId);
    }
}
