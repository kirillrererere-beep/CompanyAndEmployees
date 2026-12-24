using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void AddCompany_AddEmployees_GetEmployees_ReturnsThemAll()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("TechCorp");
        repo.AddCompany("SoftTech");
        var techCorp = context.Companies.Single(c => c.Name == "TechCorp");
        var softTech = context.Companies.Single(c => c.Name == "SoftTech");

        repo.AddEmployee("Alice", techCorp.Id);
        repo.AddEmployee("Bob", techCorp.Id);
        repo.AddEmployee("Charlie", softTech.Id);
        int aliceId = techCorp.Employees.Single(e => e.Name == "Alice").Id;
        int charlieId = softTech.Employees.Single(e => e.Name == "Charlie").Id;

        // Act
        var companies = repo.GetCompanies().ToList();
        var techEmployees = repo.GetEmployees(techCorp).ToList();
        var softEmployees = repo.GetEmployees(softTech).ToList();
        var alice = repo.GetEmployee(aliceId, techCorp.Id);
        var charlie = repo.GetEmployee(charlieId, softTech.Id);

        // Assert
        Assert.Equal(2, companies.Count);
        Assert.Contains(companies, c => c.Id == techCorp.Id && c.Name == "TechCorp");
        Assert.Contains(companies, c => c.Id == softTech.Id && c.Name == "SoftTech");

        Assert.Equal(2, techEmployees.Count);
        Assert.Contains(techEmployees, e => e.Name == "Alice");
        Assert.Contains(techEmployees, e => e.Name == "Bob");
        Assert.All(techEmployees, e => Assert.Equal(techCorp.Id, e.CompanyId));
        var onlyEmployee = Assert.Single(softEmployees);
        Assert.Equal("Charlie", onlyEmployee.Name);
        Assert.Equal(softTech.Id, onlyEmployee.CompanyId);

        Assert.NotNull(alice);
        Assert.Equal(aliceId, alice.Id);
        Assert.Equal("Alice", alice.Name);
        Assert.Equal(techCorp.Id, alice.CompanyId);
        Assert.NotNull(charlie);
        Assert.Equal(charlieId, charlie.Id);
        Assert.Equal("Charlie", charlie.Name);
        Assert.Equal(softTech.Id, charlie.CompanyId);
    }

    [Fact]
    public void AddCompanies_ClearAndReplace_CompaniesAreReplaced()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Old Company 1");
        repo.AddCompany("Old Company 2");
        var newCompanies = new List<Company>
        {
            new Company("New Company 1", 1),
            new Company("New Company 2", 2),
            new Company("New Company 3", 3)
        };

        // Act
        int count = repo.AddCompanies(newCompanies);
        var companies = repo.GetCompanies().ToList();

        // Assert
        Assert.Equal(3, count);
        Assert.Equal(3, context.Companies.Count);
        Assert.Equal(3, companies.Count);
        Assert.Contains(companies, c => c.Id == 1 && c.Name == "New Company 1");
        Assert.Contains(companies, c => c.Id == 2 && c.Name == "New Company 2");
        Assert.Contains(companies, c => c.Id == 3 && c.Name == "New Company 3");
    }
}
