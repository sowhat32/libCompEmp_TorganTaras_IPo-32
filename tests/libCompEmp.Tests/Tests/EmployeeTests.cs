using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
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
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var company = new Company("Test", 1);

        Assert.Null(repo.AddEmployee("Ivan", company));
    }

    [Fact]
    public void AddEmployee_ByCompany_CreatesAndLinks()
    {
        var repo = CreateWithFactory();
        var company = repo.AddCompany("Test")!;

        var employee = repo.AddEmployee("Ivan", company);

        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee!.CompanyId);
        Assert.Equal(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_CreatesAndLinks()
    {
        var repo = CreateWithFactory();
        var company = repo.AddCompany("Test")!;

        var employee = repo.AddEmployee("Petrov", company.Id);

        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee!.CompanyId);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddEmployee_MultipleIdsStartAtOne()
    {
        var repo = CreateWithFactory();
        var company = repo.AddCompany("Test")!;

        var e1 = repo.AddEmployee("A", company)!;
        var e2 = repo.AddEmployee("B", company)!;

        Assert.Equal(1, e1.Id);
        Assert.Equal(2, e2.Id);
    }

    [Fact]
    public void GetEmployees_ReturnsCompanyEmployees()
    {
        var repo = CreateWithFactory();
        var company = repo.AddCompany("Test")!;
        repo.AddEmployee("A", company);
        repo.AddEmployee("B", company);

        var employees = repo.GetEmployees(company).ToList();

        Assert.Equal(2, employees.Count);
    }

    [Fact]
    public void GetEmployee_ByIds_ReturnsEmployee()
    {
        var repo = CreateWithFactory();
        var company = repo.AddCompany("Test")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        var found = repo.GetEmployee(employee.Id, company.Id);

        Assert.NotNull(found);
        Assert.Equal(employee.Id, found!.Id);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    public void GetEmployee_InvalidIds_ReturnsNull(int empId, int compId)
    {
        var repo = CreateWithFactory();
        var company = repo.AddCompany("Test")!;
        repo.AddEmployee("Ivan", company);

        Assert.Null(repo.GetEmployee(empId, compId));
    }

    [Fact]
    public void UpdateEmployee_ChangesNameKeepsId()
    {
        var repo = CreateWithFactory();
        var company = repo.AddCompany("Test")!;
        var employee = repo.AddEmployee("Old", company)!;
        var update = new Employee("New", employee.Id, company.Id);

        var updated = repo.UpdateEmployee(update, company);

        Assert.NotNull(updated);
        Assert.Equal("New", updated!.Name);
        Assert.Equal(employee.Id, updated.Id);
    }

    [Fact]
    public void RemoveEmployee_RemovesFromCompany()
    {
        var repo = CreateWithFactory();
        var company = repo.AddCompany("Test")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        repo.RemoveEmployee(employee, company);

        Assert.DoesNotContain(employee, company.Employees);
    }
}