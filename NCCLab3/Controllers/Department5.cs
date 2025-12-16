using Microsoft.AspNetCore.Mvc;
using NCCLab3.Models;

namespace NCCLab3.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepository _departmentRepository;

        // Constructor Injection
        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        // GET: /Department/
        public IActionResult Index()
        {
            var departments = _departmentRepository.GetAll();
            return View(departments);
        }

        // GET: /Department/Details/5
        public IActionResult Details(int id)
        {
            var department = _departmentRepository.GetById(id);
            if (department == null) return NotFound();
            return View(department);
        }

        // GET: /Department/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Department/Create
        [HttpPost]
        public IActionResult Create(DepartmentModel department)
        {
            if (!ModelState.IsValid)
                return View(department);

            _departmentRepository.Add(department);
            return RedirectToAction("Index");
        }

        // GET: /Department/Edit/5
        public IActionResult Edit(int id)
        {
            var department = _departmentRepository.GetById(id);
            if (department == null) return NotFound();
            return View(department);
        }

        // POST: /Department/Edit
        [HttpPost]
        public IActionResult Edit(DepartmentModel department)
        {
            if (!ModelState.IsValid)
                return View(department);

            _departmentRepository.Update(department);
            return RedirectToAction("Index");
        }

        // GET: /Department/Delete/5
        public IActionResult Delete(int id)
        {
            var department = _departmentRepository.GetById(id);
            if (department == null) return NotFound();

            _departmentRepository.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
