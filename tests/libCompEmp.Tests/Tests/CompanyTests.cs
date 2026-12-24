using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_NullFactory_ReturnsNull()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);

        // Act
        var company = repo.AddCompany("Test");

        // Assert
        Assert.Null(company);
        Assert.Empty(context.Companies);
    }

    [Fact]
    public void UpdateCompany_Exists_ChangesName()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Other");
        repo.AddCompany("Original Name");
        int id = context.Companies.Single(c => c.Name == "Original Name").Id;
        var changes = new Company("Updated Name", id);

        // Act
        var updated = repo.UpdateCompany(changes);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal(id, updated.Id);
        Assert.Equal("Updated Name", updated.Name);
        Assert.Equal(2, context.Companies.Count);
        Assert.Equal("Updated Name", context.Companies.Single(c => c.Id == id).Name);
        Assert.Contains(context.Companies, c => c.Name == "Other");
    }

    [Fact]
    public void RemoveCompany_RemoveExisting_CompanyCountDecreases()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("First");
        repo.AddCompany("Second");
        var company = context.Companies.Single(c => c.Name == "Second");
        int countBefore = context.Companies.Count;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.Equal(countBefore - 1, context.Companies.Count);
        Assert.DoesNotContain(context.Companies, c => c.Id == company.Id);
        Assert.Equal("First", Assert.Single(context.Companies).Name);
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("TechCorp");
        repo.AddCompany("SoftTech");

        // Act
        var companies = repo.GetCompanies().ToList();

        // Assert
        Assert.Equal(2, companies.Count);
        Assert.Contains(companies, c => c.Name == "TechCorp");
        Assert.Contains(companies, c => c.Name == "SoftTech");
    }

    [Fact]
    public void GetCompany_InvalidId_ReturnsNull()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        context.Companies.Add(new Company("Zero", 0));
        context.Companies.Add(new Company("Negative", -5));

        // Act
        var zeroId = repo.GetCompany(0);
        var negativeId = repo.GetCompany(-5);

        // Assert
        Assert.Null(zeroId);
        Assert.Null(negativeId);
    }

    [Fact]
    public void GetCompany_ValidId_ReturnsCompany()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Other");
        repo.AddCompany("Test");
        int id = context.Companies.Single(c => c.Name == "Test").Id;

        // Act
        var company = repo.GetCompany(id);

        // Assert
        Assert.NotNull(company);
        Assert.Equal(id, company.Id);
        Assert.Equal("Test", company.Name);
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
            new Company("New Company 2", 2)
        };

        // Act
        int count = repo.AddCompanies(newCompanies);

        // Assert
        Assert.Equal(2, count);
        Assert.Equal(2, context.Companies.Count);
        Assert.Contains(context.Companies, c => c.Id == 1 && c.Name == "New Company 1");
        Assert.Contains(context.Companies, c => c.Id == 2 && c.Name == "New Company 2");
    }
}
