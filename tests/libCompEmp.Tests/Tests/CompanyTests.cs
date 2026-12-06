using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    private static Repository CreateWithFactory(out ApplicationContext ctx)
    {
        ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return repo;
    }

    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);

        var result = repo.AddCompany("Test");

        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_CreatesAndAddsToContext()
    {
        var repo = CreateWithFactory(out var ctx);

        var company = repo.AddCompany("Test");

        Assert.NotNull(company);
        Assert.Equal(1, company!.Id);
        Assert.Contains(company, ctx.Companies);
    }

    [Fact]
    public void AddCompany_MultipleIdsIncrement()
    {
        var repo = CreateWithFactory(out _);

        var c1 = repo.AddCompany("A")!;
        var c2 = repo.AddCompany("B")!;
        var c3 = repo.AddCompany("C")!;

        Assert.Equal(1, c1.Id);
        Assert.Equal(2, c2.Id);
        Assert.Equal(3, c3.Id);
    }

    [Fact]
    public void GetCompanies_ReturnsAll()
    {
        var repo = CreateWithFactory(out _);
        repo.AddCompany("A");
        repo.AddCompany("B");

        var list = repo.GetCompanies().ToList();

        Assert.NotEmpty(list);
        Assert.Equal(2, list.Count);
    }

    [Fact]
    public void GetCompany_ById_ReturnsSame()
    {
        var repo = CreateWithFactory(out _);
        var company = repo.AddCompany("Test")!;

        var found = repo.GetCompany(company.Id);

        Assert.NotNull(found);
        Assert.Equal(company.Id, found!.Id);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetCompany_InvalidId_ReturnsNull(int id)
    {
        var repo = CreateWithFactory(out _);
        repo.AddCompany("Test");

        Assert.Null(repo.GetCompany(id));
    }

    [Fact]
    public void UpdateCompany_ChangesNameKeepsId()
    {
        var repo = CreateWithFactory(out _);
        var company = repo.AddCompany("Old")!;
        var update = new Company("New", company.Id);

        var updated = repo.UpdateCompany(update);

        Assert.NotNull(updated);
        Assert.Equal("New", updated!.Name);
        Assert.Equal(company.Id, updated.Id);
    }

    [Fact]
    public void RemoveCompany_RemovesFromContextAndDetachesEmployees()
    {
        var repo = CreateWithFactory(out var ctx);
        var company = repo.AddCompany("Test")!;
        var e1 = repo.AddEmployee("E1", company)!;
        var e2 = repo.AddEmployee("E2", company)!;

        repo.RemoveCompany(company);

        Assert.DoesNotContain(company, ctx.Companies);
        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(e1.Company);
        Assert.Null(e2.Company);
    }
}