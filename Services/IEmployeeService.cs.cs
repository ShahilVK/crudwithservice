public interface IEmployeeService
{
    List<Employee> GetAll();
    Employee GetById(int id);
    Employee Add(Employee emp);
    Employee Update(Employee emp);
    bool Delete(int id);
}
