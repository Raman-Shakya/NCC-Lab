using Microsoft.AspNetCore.Mvc;
using NCCLab3.Models;

namespace NCCLab3.Controllers
{
    public class EmployeeDepartment : Controller
    {
        public List<EmployeeDepartmentModel> _employees;

        public EmployeeDepartment()
        {
            _employees = new List<EmployeeDepartmentModel>
            {
                new EmployeeDepartmentModel { Id = 1, Name = "Alice Johnson", Salary = 55000, Department = "HR" },
                new EmployeeDepartmentModel { Id = 2, Name = "Bob Smith", Salary = 60000, Department = "Finance" },
                new EmployeeDepartmentModel { Id = 3, Name = "Charlie Brown", Salary = 50000, Department = "IT" },
                new EmployeeDepartmentModel { Id = 4, Name = "Diana Prince", Salary = 75000, Department = "Management" },
                new EmployeeDepartmentModel { Id = 5, Name = "Ethan Hunt", Salary = 65000, Department = "Operations" }
            };
        }

        public IActionResult Index()
        {
            return View(_employees);
        }

        public IActionResult Details(int Id)
        {
            EmployeeDepartmentModel employee = _employees.Find(emp => emp.Id == Id);
            return View(employee);
        }
    }
}
