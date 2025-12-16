using Microsoft.AspNetCore.Mvc;
using NCCLab3.Models;

namespace NCCLab3.Controllers
{
    public class Employee : Controller
    {
        public List<EmployeeModel> _employees;

        public Employee()
        {
            _employees = new List<EmployeeModel>
            {
                new EmployeeModel { Id = 1, Name = "Alice Johnson", Salary = 55000 },
                new EmployeeModel { Id = 2, Name = "Bob Smith", Salary = 60000 },
                new EmployeeModel { Id = 3, Name = "Charlie Brown", Salary = 50000 },
                new EmployeeModel { Id = 4, Name = "Diana Prince", Salary = 75000 },
                new EmployeeModel { Id = 5, Name = "Ethan Hunt", Salary = 65000 }
            };
        }

        public IActionResult Index()
        {
            return View(_employees);
        }

        public IActionResult Details(int Id)
        {
            EmployeeModel employee = _employees.Find(emp => emp.Id == Id);
            return View(employee);
        }
    }
}
