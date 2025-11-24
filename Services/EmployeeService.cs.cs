public class EmployeeService : IEmployeeService
{
    private List<Employee> employees = new List<Employee>()
    {
        new Employee { Id = 1, Name = "Shahil" },
        new Employee { Id = 2, Name = "Rahul" }
    };

    public List<Employee> GetAll() => employees;

    public Employee GetById(int id)
    {
        return employees.FirstOrDefault(e => e.Id == id);
    }

    public Employee Add(Employee emp)
    {
        emp.Id = employees.Max(e => e.Id) + 1;
        employees.Add(emp);
        return emp;
    }

    public Employee Update(Employee emp)
    {
        var existing = employees.FirstOrDefault(e => e.Id == emp.Id);
        if (existing == null) return null;

        existing.Name = emp.Name;
        return existing;
    }

    public bool Delete(int id)
    {
        var existing = employees.FirstOrDefault(e => e.Id == id);
        if (existing == null) return false;

        employees.Remove(existing);
        return true;
    }
}
