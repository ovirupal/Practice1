namespace Practice1.Models
{
    public class SQLRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        public SQLRepository(AppDbContext context)
        {
            _context = context;
        }
        public Employee AddEmployee(Employee employee)
        {
            _context.employees.Add(employee);
            _context.SaveChanges();
            return employee;
        }

        public Employee DeleteEmployee(int id)
        {
            Employee emp= _context.employees.Find(id);

            if (emp != null)
            {
                _context.employees.Remove(emp);
                _context.SaveChanges();
            }
            return emp;
        }

        public IEnumerable<Employee> GetAllEmployee()
        {
            return _context.employees;
        }

        public Employee GetEmployee(int id)
        {
           return _context.employees.Find(id) as Employee;
        }

        public Employee UpdateEmployee(Employee updateEmployee)
        {
            var employee= _context.employees.Attach(updateEmployee);
            employee.State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            _context.SaveChanges();
            return updateEmployee;
        }


    }
}
