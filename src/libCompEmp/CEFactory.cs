using System;
using System.Collections.Generic;
using System.Linq;

namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed = false;

    public CEFactory(Repository repository)
    {
        _repo = repository;
    }

    public Company CreateCompany(string companyName)
    {
        // Получаем ID для новой компании: либо 1 (если пусто), либо Max + 1
        int newId = _repo.Context.Companies.Count == 0 ? 1 : _repo.Context.Companies.Max(c => c.Id) + 1;

        var company = new Company(companyName, newId);

        // ВАЖНО: добавляем компанию в контекст сразу — это исправляет баг с GetEmployee
        _repo.Context.Companies.Add(company);

        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        var existingCompany = _repo.GetCompany(companyId);
        if (existingCompany == null) 
            return null;

            // Вычисляем ID сотрудника
        int newEmployeeId = existingCompany.Employees.Count == 0 ? 1 : existingCompany.Employees.Max(e => e.Id) + 1;

        var employee = new Employee(employeeName, newEmployeeId, existingCompany);
        existingCompany.Employees.Add(employee);

        return employee;
    }

    public Employee? CreateEmployee(string employeeName, Company company)
        {
        // Если компания не найдена в репозитории — добавляем её через фабрику
        if (company != null && _repo.GetCompany(company.Id) == null)
            {
            if (string.IsNullOrEmpty(company.Name))
                return null;

            var createdCompany = CreateCompany(company.Name);
            company = createdCompany ?? company;
            }

        // Проверяем, что компания реально существует в репозитории
        if (company == null || _repo.GetCompany(company.Id) == null)
            return null;

        // Вычисляем ID сотрудника — уже проверено, что GetCompany вернёт не null
        var existingCompanyForIdCalc = _repo.GetCompany(company.Id);
        if (existingCompanyForIdCalc == null)
            return null;
            
        int newEmployeeId = existingCompanyForIdCalc.Employees.Count == 0 ? 1 : existingCompanyForIdCalc.Employees.Max(e => e.Id) + 1;

        var employee = new Employee(employeeName, newEmployeeId, company);

        // Добавляем в список сотрудников компании
        if (company.Employees != null)
            company.Employees.Add(employee);

        return employee;
        }

        public void Dispose()
    {
        if (!_disposed)
        {
            // Освобождение ресурсов (сейчас нет, но паттерн важен)
            _disposed = true;
}
        GC.SuppressFinalize(this);
    }
}
