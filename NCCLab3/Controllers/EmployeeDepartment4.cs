using Microsoft.AspNetCore.Mvc;
using NCCLab3.Models;

namespace NCCLab3.Controllers
{
    public class EmployeeDepartment4 : Controller
    {
        public static List<EmployeeDepartmentModel> _employees = new List<EmployeeDepartmentModel>
        {
            new EmployeeDepartmentModel { Id = 1, Name = "Alice Johnson", Salary = 55000, Department = "HR" },
            new EmployeeDepartmentModel { Id = 2, Name = "Bob Smith", Salary = 60000, Department = "Finance" },
            new EmployeeDepartmentModel { Id = 3, Name = "Charlie Brown", Salary = 50000, Department = "IT" },
            new EmployeeDepartmentModel { Id = 4, Name = "Diana Prince", Salary = 75000, Department = "Management" },
            new EmployeeDepartmentModel { Id = 5, Name = "Ethan Hunt", Salary = 65000, Department = "Operations" }
        };

        public IActionResult Index()
        {
            return View(_employees);
        }

        public IActionResult Details(int Id)
        {
            EmployeeDepartmentModel employee = _employees.Find(emp => emp.Id == Id);
            return View(employee);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult FormHandler(EmployeeDepartmentModel employee)
        {
            if (!ModelState.IsValid)
            {
                 //Show the same form again with validation errors
                return View("Create", employee);
            }
            _employees.Add(employee);
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            EmployeeDepartmentModel employee = _employees.Find(emp => emp.Id == id);
            if (employee == null)
                return NotFound();

            return View(employee); // pass the employee to pre-fill the form
        }
        [HttpPost]
        public IActionResult EditHandler(EmployeeDepartmentModel employee)
        {
            EmployeeDepartmentModel current_employee = _employees.Find(emp => emp.Id == employee.Id);
            //current_employee.Id = employee.Id;
            current_employee.Name = employee.Name;
            current_employee.Salary = employee.Salary;
            current_employee.Department = employee.Department;
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            EmployeeDepartmentModel employee = _employees.Find(emp => emp.Id == id);
            _employees.Remove(employee);

            return RedirectToAction("Index"); // pass the employee to pre-fill the form
        }
    }
}
