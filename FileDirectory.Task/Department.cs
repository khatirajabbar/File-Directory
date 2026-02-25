namespace FileDirectory.Task;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Employee> Employees { get; set; } = new List<Employee>();

    public void AddEmployee(Employee employee)
    {
        Employees.Add(employee);
    }

    public Employee GetEmployeeById(int id)
    {
        return Employees.Find(e => e.Id == id);
    }

    public void RemoveEmployee(int id)
    {
        Employee emp = GetEmployeeById(id);
        if (emp != null)
        {
            Employees.Remove(emp);
        }
    }
}