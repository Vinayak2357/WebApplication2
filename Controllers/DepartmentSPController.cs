using WebApplication2.Models;
using WebApplication2.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    public class DepartmentSPController : Controller
    {
        private readonly IDepartmentMasterSPRepository _departmentRepository;

        public DepartmentSPController(IDepartmentMasterSPRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        // GET: DepartmentSP
        public IActionResult Index()
        {
            var departments = _departmentRepository.GetAllDepartments();
            return View(departments);
        }

        // GET: DepartmentSP/Details/5
        public IActionResult Details(int id)
        {
            var department = _departmentRepository.GetDepartmentById(id);
            if (department == null)
            {
                return NotFound();
            }
            return View(department);
        }

        // GET: DepartmentSP/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DepartmentSP/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DepartmentSPMaster department)
        {
            if (ModelState.IsValid)
            {
                _departmentRepository.AddDepartment(department);
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }

        // GET: DepartmentSP/Edit/5
        public IActionResult Edit(int id)
        {
            var department = _departmentRepository.GetDepartmentById(id);
            if (department == null)
            {
                return NotFound();
            }
            return View(department);
        }

        // POST: DepartmentSP/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DepartmentSPMaster department)
        {
            if (id != department.DepartmentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _departmentRepository.UpdateDepartment(department);
                return RedirectToAction(nameof(Index));
            }

            return View(department);
        }

        // GET: DepartmentSP/Delete/5
        public IActionResult Delete(int id)
        {
            var department = _departmentRepository.GetDepartmentById(id);
            if (department == null)
            {
                return NotFound();
            }
            return View(department);
        }

        // POST: DepartmentSP/Delete/5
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
