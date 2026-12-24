namespace libCompEmp;

public class CompanyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<EmployeeDto> Employees { get; set; } = new();
}