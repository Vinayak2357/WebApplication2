using WebApplication2.Models;
using WebApplication2.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    public class DepartmentIQController : Controller
    {
        private readonly IDepartmentMasterIQRepository _departmentRepository;

        public DepartmentIQController(IDepartmentMasterIQRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        // GET: DepartmentIQ
        public IActionResult Index()
        {
            var departments = _departmentRepository.GetAllDepartments();
            return View(departments);
        }

        // GET: DepartmentIQ/Details/5
        public IActionResult Details(int id)
        {
            var department = _departmentRepository.GetDepartmentById(id);
            if (department == null)
            {
                return NotFound();
            }
            return View(department);
        }

        // GET: DepartmentIQ/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DepartmentIQ/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DepartmentADOMaster department)
        {
            if (ModelState.IsValid)
            {
                _departmentRepository.AddDepartment(department);
                TempData["SuccessMessage"] = "Department added successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }

        // GET: DepartmentIQ/Edit/5
        public IActionResult Edit(int id)
        {
            var department = _departmentRepository.GetDepartmentById(id);
            if (department == null)
            {
                return NotFound();
            }
            return View(department);
        }

        // POST: DepartmentIQ/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DepartmentADOMaster department)
        {
            if (id != department.DepartmentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _departmentRepository.UpdateDepartment(department);
                TempData["SuccessMessage"] = "Department updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(department);
        }

        // GET: DepartmentIQ/Delete/5
        public IActionResult Delete(int id)
        {
            var department = _departmentRepository.GetDepartmentById(id);
            if (department == null)
            {
                return NotFound();
            }
            return View(department);
        }

        // ✅ POST: DepartmentIQ/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _departmentRepository.DeleteDepartment(id);
                TempData["SuccessMessage"] = "Department deleted successfully.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message; // Message from repository
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred while deleting the department.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
