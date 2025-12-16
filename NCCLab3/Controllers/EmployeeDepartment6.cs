using Microsoft.AspNetCore.Mvc;
using NCCLab3.Models;

namespace NCCLab3.Controllers
{
    public class EmployeeDepartment6: Controller
    {
        private readonly IEmployeeRepository6 _employeeRepository;

        // Constructor injection
        public EmployeeDepartment6(IEmployeeRepository6 employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        // GET: /EmployeeDepartment4/
        public IActionResult Index()
        {
            var employees = _employeeRepository.GetAll();
            return View(employees);
        }

        // GET: /EmployeeDepartment4/Details/5
        public IActionResult Details(int id)
        {
            var employee = _employeeRepository.GetById(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        // GET: /EmployeeDepartment4/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /EmployeeDepartment4/Create
        [HttpPost]
        public IActionResult Create(EmployeeDepartmentModel employee)
        {
            if (!ModelState.IsValid)
            {
                return View(employee);
            }
            _employeeRepository.Add(employee);
            return RedirectToAction("Index");
        }

        // GET: /EmployeeDepartment4/Edit/5
        public IActionResult Edit(int id)
        {
            var employee = _employeeRepository.GetById(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        // POST: /EmployeeDepartment4/Edit
        [HttpPost]
        public IActionResult EditHandler(EmployeeDepartmentModel employee)
        {
            if (!ModelState.IsValid)
            {
                return View(employee);
            }
            _employeeRepository.Update(employee);
            return RedirectToAction("Index");
        }

        // GET: /EmployeeDepartment4/Delete/5
        public IActionResult Delete(int id)
        {
            var employee = _employeeRepository.GetById(id);
            if (employee == null) return NotFound();

            _employeeRepository.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
