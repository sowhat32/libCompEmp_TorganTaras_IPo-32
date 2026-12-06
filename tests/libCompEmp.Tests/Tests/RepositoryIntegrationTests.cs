using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    private static Repository CreateWithFactory()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return repo;
    }

    [Fact]
    public void FullScenario_CompaniesAndEmployees()
    {
        var repo = CreateWithFactory();

        var tech = repo.AddCompany("TechCorp")!;
        var soft = repo.AddCompany("SoftStudio")!;

        var ivan = repo.AddEmployee("Иван", tech)!;
        var maria = repo.AddEmployee("Мария", tech)!;
        var alex = repo.AddEmployee("Алекс", soft)!;

        Assert.Contains(tech, repo.Context.Companies);
        Assert.Contains(soft, repo.Context.Companies);
        Assert.Equal(tech.Id, ivan.CompanyId);
        Assert.Equal(tech.Id, maria.CompanyId);
        Assert.Equal(soft.Id, alex.CompanyId);
        Assert.NotNull(repo.GetCompany(tech.Id));
        Assert.NotNull(repo.GetEmployee(ivan.Id, tech.Id));
        Assert.Equal(2, repo.GetEmployees(tech).Count());
        Assert.Single(repo.GetEmployees(soft));
    }

    [Fact]
    public void RemoveCompany_CascadesEmployees()
    {
        var repo = CreateWithFactory();
        var company = repo.AddCompany("CascadeCompany")!;
        var emp1 = repo.AddEmployee("Employee 1", company)!;
        var emp2 = repo.AddEmployee("Employee 2", company)!;
        int companyId = company.Id;

        repo.RemoveCompany(company);

        Assert.Null(repo.GetCompany(companyId));
        Assert.Null(repo.GetEmployee(emp1.Id, companyId));
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }
}