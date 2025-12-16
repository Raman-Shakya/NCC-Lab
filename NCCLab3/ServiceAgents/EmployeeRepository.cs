using System.Collections.Generic;
using System.Linq;

namespace NCCLab3.Models
{
    public interface IEmployeeRepository
    {
        IEnumerable<EmployeeDepartmentModel> GetAll();
        EmployeeDepartmentModel GetById(int id);
        void Add(EmployeeDepartmentModel employee);
        void Update(EmployeeDepartmentModel employee);
        void Delete(int id);
    }

    public class EmployeeRepository : IEmployeeRepository
    {
        // In-memory data store (for now, you can replace with DB later)
        private static List<EmployeeDepartmentModel> employees = new List<EmployeeDepartmentModel>()
        {
            new EmployeeDepartmentModel { Id = 1, Name = "John Doe", Department = "IT", Salary = 50000 },
            new EmployeeDepartmentModel { Id = 2, Name = "Jane Smith", Department = "HR", Salary = 45000 }
        };

        public IEnumerable<EmployeeDepartmentModel> GetAll()
        {
            return employees;
        }

        public EmployeeDepartmentModel GetById(int id)
        {
            return employees.FirstOrDefault(e => e.Id == id);
        }

        public void Add(EmployeeDepartmentModel employee)
        {
            // Auto-increment Id (if needed)
            if (employees.Any())
                employee.Id = employees.Max(e => e.Id) + 1;
            else
                employee.Id = 1;

            employees.Add(employee);
        }

        public void Update(EmployeeDepartmentModel employee)
        {
            EmployeeDepartmentModel existing = GetById(employee.Id);
            if (existing != null)
            {
                existing.Name = employee.Name;
                existing.Department = employee.Department;
                existing.Salary = employee.Salary;
            }
        }

        public void Delete(int id)
        {
            var employee = GetById(id);
            if (employee != null)
            {
                employees.Remove(employee);
            }
        }
    }
}
