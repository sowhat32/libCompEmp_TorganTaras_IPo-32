using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repo;

    public Menu()
    {
        _repo = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");

            var choice = ConsoleInput.ReadInt("Выберите пункт: ");
            switch (choice)
            {
                case 1: CompanyMenu(); break;
                case 2: EmployeeMenu(); break;
                case 3: ViewData(); break;
                case 4: ClearAll(); break;
                case 5: return;
                default: ViewUtils.PrintError("Неверный пункт меню."); break;
            }
        }
    }

    private void CompanyMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");

            var choice = ConsoleInput.ReadInt("Выберите пункт: ");
            switch (choice)
            {
                case 1: AddCompany(); break;
                case 2: ShowCompanies(); break;
                case 3: UpdateCompany(); break;
                case 4: DeleteCompany(); break;
                case 5: return;
                default: ViewUtils.PrintError("Неверный пункт меню."); break;
            }
        }
    }

    private void EmployeeMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");

            var choice = ConsoleInput.ReadInt("Выберите пункт: ");
            switch (choice)
            {
                case 1: AddEmployee(); break;
                case 2: ShowEmployees(); break;
                case 3: UpdateEmployee(); break;
                case 4: DeleteEmployee(); break;
                case 5: return;
                default: ViewUtils.PrintError("Неверный пункт меню."); break;
            }
        }
    }

    private void Pause()
    {
        Console.WriteLine("\nНажмите Enter для возврата в меню...");
        Console.ReadLine();
    }

    private void AddCompany()
    {
        ViewUtils.PrintHeader("Добавление компании");
        var name = ConsoleInput.ReadString("Введите название компании: ");
        if (name is null)
        {
            ViewUtils.PrintError("Название не может быть пустым.");
            Pause();
            return;
        }

        var company = _repo.AddCompany(name);
        if (company is null)
            ViewUtils.PrintError("Не удалось создать компанию.");
        else
            ViewUtils.PrintMessage($"Компания успешно создана: [ID: {company.Id}] {company.Name}");

        Pause();
    }

    private void ShowCompanies()
    {
        ViewUtils.PrintHeader("Список компаний");
        var companies = _repo.GetCompanies().ToList();
        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Компаний нет.");
        }
        else
        {
            foreach (var c in companies)
                ViewUtils.PrintCompanyInfo(c);
        }

        Pause();
    }

    private void UpdateCompany()
    {
        ViewUtils.PrintHeader("Обновление компании");
        var id = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(id);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Pause();
            return;
        }

        ViewUtils.PrintMessage($"Текущее название: {company.Name}");
        var newName = ConsoleInput.ReadString("Новое название (Enter - отмена): ");
        if (newName is null)
        {
            ViewUtils.PrintMessage("Действие отменено.");
            Pause();
            return;
        }

        var updated = _repo.UpdateCompany(new Company(newName, company.Id));
        if (updated is null)
            ViewUtils.PrintError("Не удалось обновить компанию.");
        else
            ViewUtils.PrintMessage($"Компания успешно обновлена: [ID: {updated.Id}] {updated.Name}");

        Pause();
    }

    private void DeleteCompany()
    {
        ViewUtils.PrintHeader("Удаление компании");
        var id = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(id);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Pause();
            return;
        }

        ViewUtils.PrintCompanyInfo(company);
        if (!ConsoleInput.Confirm($"Вы уверены, что хотите удалить компанию '{company.Name}'? (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            Pause();
            return;
        }

        _repo.RemoveCompany(company);
        ViewUtils.PrintMessage("Компания успешно удалена.");
        Pause();
    }

    private void AddEmployee()
    {
        ViewUtils.PrintHeader("Добавление сотрудника");
        var companyId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Pause();
            return;
        }

        var name = ConsoleInput.ReadString("Введите имя сотрудника: ");
        if (name is null)
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
            Pause();
            return;
        }

        var employee = _repo.AddEmployee(name, company);
        if (employee is null)
            ViewUtils.PrintError("Не удалось создать сотрудника.");
        else
            ViewUtils.PrintMessage($"Сотрудник успешно создан: [ID: {employee.Id}] {employee.Name}");

        Pause();
    }

    private void ShowEmployees()
    {
        ViewUtils.PrintHeader("Список сотрудников");
        var companies = _repo.GetCompanies().ToList();
        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Компаний нет.");
            Pause();
            return;
        }

        foreach (var c in companies)
        {
            ViewUtils.PrintCompanyInfo(c);
            var employees = _repo.GetEmployees(c).ToList();
            if (employees.Count == 0)
                Console.WriteLine("  (сотрудников нет)");
            else
                foreach (var e in employees)
                    ViewUtils.PrintEmployeeInfo(e);
        }

        Pause();
    }

    private void UpdateEmployee()
    {
        ViewUtils.PrintHeader("Обновление сотрудника");
        var companyId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Pause();
            return;
        }

        var empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
        var employee = _repo.GetEmployee(empId, companyId);
        if (employee is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            Pause();
            return;
        }

        ViewUtils.PrintMessage($"Текущее имя: {employee.Name}");
        var newName = ConsoleInput.ReadString("Новое имя (Enter - отмена): ");
        if (newName is null)
        {
            ViewUtils.PrintMessage("Действие отменено.");
            Pause();
            return;
        }

        var update = new Employee(newName, employee.Id, companyId);
        var updated = _repo.UpdateEmployee(update, company);
        if (updated is null)
            ViewUtils.PrintError("Не удалось обновить сотрудника.");
        else
            ViewUtils.PrintMessage($"Сотрудник успешно обновлён: [ID: {updated.Id}] {updated.Name}");

        Pause();
    }

    private void DeleteEmployee()
    {
        ViewUtils.PrintHeader("Удаление сотрудника");
        var companyId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Pause();
            return;
        }

        var empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
        var employee = _repo.GetEmployee(empId, companyId);
        if (employee is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            Pause();
            return;
        }

        ViewUtils.PrintEmployeeInfo(employee);
        if (!ConsoleInput.Confirm($"Вы уверены, что хотите удалить сотрудника '{employee.Name}'? (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            Pause();
            return;
        }

        _repo.RemoveEmployee(employee, company);
        ViewUtils.PrintMessage("Сотрудник успешно удалён.");
        Pause();
    }

    private void ViewData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var companies = _repo.GetCompanies().ToList();
        Console.WriteLine($"Всего компаний: {companies.Count}");

        foreach (var c in companies)
        {
            ViewUtils.PrintCompanyInfo(c);
            foreach (var e in c.Employees)
                ViewUtils.PrintEmployeeInfo(e);
        }

        Pause();
    }

    private void ClearAll()
    {
        ViewUtils.PrintHeader("Очистка всех данных");
        if (!ConsoleInput.Confirm("Вы уверены, что хотите удалить ВСЕ данные? (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            Pause();
            return;
        }

        _repo.Context.Companies.Clear();
        ViewUtils.PrintMessage("Все данные успешно очищены.");
        Pause();
    }
}