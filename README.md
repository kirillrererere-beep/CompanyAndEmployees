
# Контрольное задание: Модульное и интеграционное тестирование библиотеки «Компании и сотрудники» (C#, xUnit)

## Результаты контрольной работы

В Visual Studio 2026 и через `dotnet test` на .NET 10 пройдены все 17 тестов xUnit. Из них 7 проверяют компании, 8 проверяют сотрудников и 2 проверяют совместную работу методов.

[Сопроводительная записка с результатами запуска](<docs/Сопроводительная записка.pdf>) · [Исходный код тестов](tests/libCompEmp.Tests/Tests)

Для запуска из папки с файлом решения выполните `dotnet test CompanyAndEmployees.sln`.

## 1. Общие сведения

- Дисциплина: «Поддержка и тестирование программных модулей».
- Тема: написание модульных и интеграционных тестов к готовому .NET-модулю.
- Инструменты: .NET SDK, C#, фреймворк xUnit, средство запуска `dotnet test`.
- Формат сдачи: каталог `tests/libCompEmp.Tests` (проект + исходники тестов).

## 2. Исходное состояние

В корне репозитория — решение `CompanyAndEmployees.sln`:

- `src/libCompEmp` — тестируемая библиотека (пространство имён `libCompEmp`), публичный API:
  - `Company` — `int Id` (private set), `string Name`, `List<Employee> Employees`, конструктор `Company(string name, int id)`;
  - `Employee` — `int Id` (private set), `string Name`, `int CompanyId`, `Company? Company`, конструкторы `Employee(string name, int id, int companyId)` и `Employee(string name, int id, Company company)`;
  - `ApplicationContext` — `ObservableCollection<Company> Companies`;
  - `IRepository`, `Repository(ApplicationContext context)` — `AddCompany`, `AddCompanies`, `UpdateCompany`, `RemoveCompany`, `GetCompany`, `GetCompanies`, `AddEmployee` (2 перегрузки), `AddEmployees`, `UpdateEmployee`, `RemoveEmployee`, `GetEmployee`, `GetEmployees`, `FactoryRegistration(CEFactory)`;
  - `CEFactory : IDisposable` — `CreateCompany(string)`, `CreateEmployee(string, int)`, `CreateEmployee(string, Company)`.
- `src/CEConsole` — консольное приложение (не используется).
- Каталог `tests/` не содержит проекта тестов — его вы создаёте.
- Решение `CompanyAndEmployees.sln` уже содержит группу «tests» и ссылку на проект `tests\libCompEmp.Tests\libCompEmp.Tests.csproj` — создайте проект ровно по этому пути и с этим именем, тогда он автоматически попадёт в решение (иначе добавьте его в группу «tests» вручную).

## 3. Цель задания

Создать проект тестов `libCompEmp.Tests`, содержащий **ровно 17 тестов** в **ровно 3 классах** (`CompanyTests` — 7, `EmployeeTests` — 8, `RepositoryIntegrationTests` — 2) с именами и сценариями из п. 5, и получить результат `dotnet test` — все тесты проходят. Допиленные «лишние» или пропущенные тесты отклоняют соответствие эталону.

## 4. Требования к проекту (жёстко)

1. Путь и имя: `tests/libCompEmp.Tests/libCompEmp.Tests.csproj`.
2. Пространство имён тестовых классов: `libCompEmp.Tests.Tests` (проект `libCompEmp.Tests` + папка `Tests`).
3. Источники тестов — ровно 3 файла в подкаталоге `Tests/`:
   `Tests/CompanyTests.cs`, `Tests/EmployeeTests.cs`, `Tests/RepositoryIntegrationTests.cs`.
4. Каждый тест **изолирован**: собственные `ApplicationContext`, `Repository`, `CEFactory`; статические поля и глобальное состояние запрещены; порядок выполнения не влияет на результат.
5. Структура каждого теста: явные блоки `// Arrange`, `// Act`, `// Assert`; атрибут `[Fact]`; осмысленные имена `Действие_Условие_Результат`.
6. Библиотека `src/libCompEmp` не модифицируется. Дефекты фиксируются только тестами и отчётом.

## 5. Требования к содержанию (ровно 17 тестов; имена методов — точные)

Общие правила для всех тестов:
- Регистрация фабрики: `var factory = new CEFactory(repo); repo.FactoryRegistration(factory);`
- ID компании/сотрудника после `Add*` брать из контекста: `context.Companies.First().Id` (фабрика может назначить свой ID).
- Отрицательные сценарии проверяются через `Assert.Null(...)`.

### 5.1. `CompanyTests` — ровно 7 тестов

| # | Имя метода | Сценарий и ожидаемый результат |
|---|---|---|
| 1 | `AddCompany_NullFactory_ReturnsNull` | `Repository` без `FactoryRegistration`; `AddCompany("Test")` возвращает `null` |
| 2 | `UpdateCompany_Exists_ChangesName` | с фабрикой: `AddCompany("Original Name")`, изменить `Name` на `"Updated Name"`, `UpdateCompany(...)` возвращает объект с `Name == "Updated Name"` |
| 3 | `RemoveCompany_RemoveExisting_CompanyCountDecreases` | с фабрикой: добавить компанию, `RemoveCompany(...)`; `context.Companies.Count` уменьшается на 1 |
| 4 | `GetCompanies_ReturnsAllCompanies` | с фабрикой: 2 компании; `GetCompanies()` содержит ровно 2 |
| 5 | `GetCompany_InvalidId_ReturnsNull` | без фабрики: `GetCompany(0)` и `GetCompany(-5)` — оба `null` |
| 6 | `GetCompany_ValidId_ReturnsCompany` | с фабрикой: `AddCompany("Test")`; `GetCompany(id)` не null, `Name == "Test"` |
| 7 | `AddCompanies_ClearAndReplace_CompaniesAreReplaced` | с фабрикой: 2 «старые» компании; `AddCompanies(new List<Company>{ new Company("New Company 1", 1), new Company("New Company 2", 2) })` возвращает 2; `context.Companies` содержит ровно 2 (замена, а не добавление) |

### 5.2. `EmployeeTests` — ровно 8 тестов

| # | Имя метода | Сценарий и ожидаемый результат |
|---|---|---|
| 1 | `AddEmployee_StringAndCompany_NullFactory_ReturnsNull` | без фабрики: `AddEmployee("John Doe", company)` (перегрузка с `Company`) возвращает `null` |
| 2 | `AddEmployee_StringAndCompanyId_ValidFactory_CreatesEmployee` | с фабрикой: создать компанию, `AddEmployee("John Doe", companyId)` (перегрузка с `int`) возвращает объект с `Name == "John Doe"` |
| 3 | `AddEmployees_ListAndCompany_ReplacesEmployees` | с фабрикой: список из 2 `Employee("John", 1, id)`, `Employee("Jane", 2, id)`; `AddEmployees(list, company)` возвращает 2; `company.Employees.Count == 2` |
| 4 | `UpdateEmployee_Exists_ChangesName` | с фабрикой: `AddEmployee("Original Name", companyId)`, изменить `Name` на `"Updated Name"`, `UpdateEmployee(...)` — `Name == "Updated Name"` |
| 5 | `RemoveEmployee_RemoveExisting_EmployeeCountDecreases` | с фабрикой: добавить сотрудника, `RemoveEmployee(...)`; `company.Employees.Count` уменьшается на 1 |
| 6 | `GetEmployees_ReturnsAllEmployees` | с фабрикой: 2 сотрудника; `GetEmployees(company)` содержит ровно 2 |
| 7 | `GetEmployee_InvalidIds_ReturnsNull` | без фабрики: `GetEmployee(0, 1)` и `GetEmployee(-5, -1)` — оба `null` |
| 8 | `GetEmployee_ValidIds_ReturnsEmployee` | с фабрикой: `AddEmployee("John Doe", companyId)`; `GetEmployee(emp.Id, companyId)` возвращает сотрудника с тем же `Id` и `Name` |

### 5.3. `RepositoryIntegrationTests` — ровно 2 теста

| # | Имя метода | Сценарий и ожидаемый результат |
|---|---|---|
| 1 | `AddCompany_AddEmployees_GetEmployees_ReturnsThemAll` | сквозной: компании `TechCorp` (2 сотрудника: Alice, Bob) и `SoftTech` (1 сотрудник: Charlie); `GetCompanies()` — 2; `GetEmployees(TechCorp)` — 2; `GetEmployees(SoftTech)` — 1; `GetEmployee(id, companyId)` возвращает `Alice` и `Charlie` соответственно |
| 2 | `AddCompanies_ClearAndReplace_CompaniesAreReplaced` | с фабрикой: 2 «старые» компании; `AddCompanies` со списком из 3 `Company` (ID 1, 2, 3) возвращает 3; `context.Companies.Count == 3` |

## 6. Требования к отчёту

Полный вывод `dotnet test` (17/17 Passed).
