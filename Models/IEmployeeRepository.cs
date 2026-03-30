namespace Practice1.Models
{
    public interface IEmployeeRepository
    {
       Employee GetEmployee(int id);

       
        IEnumerable<Employee> GetAllEmployee();

        Employee AddEmployee(Employee employee);

        Employee UpdateEmployee(Employee updateEmployee);

        Employee DeleteEmployee(int id);


    }
}
