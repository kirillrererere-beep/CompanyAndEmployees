using System;
using System.Collections.Generic;
using System.Linq;

namespace libCompEmp;

public class Repository : IRepository
{
    public CEFactory? _factory { get; private set; }
    public ApplicationContext Context { get; private set; }

    public Repository(ApplicationContext context)
    {
        Context = context;
    }

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory;
    }

    // Методы для работы с компаниями

    public int AddCompanies(List<Company> companieslist)
    {
        if (companieslist.Count > 0) 
        {
            Context.Companies.Clear();
            foreach (Company company in companieslist)
            {
                Context.Companies.Add(company);
            }
            return Context.Companies.Count;
        }
        return 0;
    }

    public Company? AddCompany(string companyName)
    {
        if(_factory != null)
            return _factory.CreateCompany(companyName);
        return null;
    }

    public Company? UpdateCompany(Company company)
    {
        var existingCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (existingCompany != null)
        {
            existingCompany.Name = company.Name;
            //Employees list is handled separately
            return this.GetCompany(company.Id); // Возвращаем обновлённую копию из контекста
        }
        return null;
    }

    public void RemoveCompany(Company company)
    {
        Context.Companies.Remove(company);
    }

    public IEnumerable<Company> GetCompanies()
    {
        return Context.Companies;
    }

    public Company? GetCompany(int id)
    {
        if (id <= 0) return null;
        return Context.Companies.FirstOrDefault(c => c.Id == id);
    }

    // Методы для работы с сотрудниками

    public Employee? AddEmployee(string employeeName, Company company)
    {
        if(_factory != null)
            return _factory.CreateEmployee(employeeName, company);
        return null;
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if(_factory != null)
            return _factory.CreateEmployee(employeeName, companyId);
        return null;
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        var existCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        // Убрана проверка по имени — она была ошибкой. Достаточно совпадения ID.
        if (existCompany != null)
        {
            existCompany.Employees.Clear();
            existCompany.Employees.AddRange(emplist);
            return existCompany.Employees.Count;
        }
        return 0;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        // Ищем сотрудника в списке компании *из контекста*, а не по ссылке
        var existingEmployee = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existingEmployee != null)
        {
            existingEmployee.Name = employee.Name;
            existingEmployee.CompanyId = employee.CompanyId; 
            return existingEmployee;
        }
        return null;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        company.Employees.Remove(employee);
    }

    public IEnumerable<Employee> GetEmployees(Company company)
    {
        return company.Employees;
    }

    // ИСПРАВЛЕННЫЙ МЕТОД: теперь ищем в контексте, а не только по ссылке
    public Employee? GetEmployee(int employeeId, int companyId)
    {
        if (employeeId <= 0 || companyId <= 0) return null;

        var company = this.GetCompany(companyId);
        if (company == null) return null;
        
        // Ищем в списке сотрудников *этой* компании
        return company.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}
