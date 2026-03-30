using System.Collections.Immutable;

namespace Practice1.Models
{
    public class MockEmployeeRepository : IEmployeeRepository
    {

        public List<Employee> emp;

        public MockEmployeeRepository()
        {
            emp = new List<Employee>() { 
            new Employee{Id=1, Name="Rupal", Department=Dept.IT},
            new Employee{ Id=2, Name="Pramil",Department=Dept.Computer},
            new Employee{Id=3, Name="Sanchita", Department=Dept.Civil}
            };
        }

        public Employee AddEmployee(Employee employee)
        {
            employee.Id = emp.Max(e => e.Id) + 1;
            emp.Add(employee);
            return employee;
        }

        public Employee DeleteEmployee(int id)
        {
          Employee emp1= emp.FirstOrDefault(e=> e.Id==id) ;
            emp.Remove(emp1);
            return emp1;

        }

        public IEnumerable<Employee> GetAllEmployee()
        {
            return emp;
        }

        public Employee GetEmployee(int id)
        {
            return emp.FirstOrDefault(x => x.Id == id);
        }

        public Employee UpdateEmployee(Employee updateEmployee)
        {
            Employee emp1=emp.FirstOrDefault(e=>e.Id==updateEmployee.Id);
            emp1.Name= updateEmployee.Name;
            emp1.Department=updateEmployee.Department;
            emp1.Email=updateEmployee.Email;
            return emp1;
        }
    }
}
