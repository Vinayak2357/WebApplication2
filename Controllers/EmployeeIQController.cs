using WebApplication2.Models;
using WebApplication2.IRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication2.Controllers
{
    public class EmployeeIQController : Controller
    {
        private readonly IEmployeeMasterIQRepository _employeeRepository;
        private readonly IDepartmentMasterIQRepository _departmentRepository;
        private readonly IDesignationMasterIQRepository _designationRepository;

        public EmployeeIQController(
            IEmployeeMasterIQRepository employeeRepository,
            IDepartmentMasterIQRepository departmentRepository,
            IDesignationMasterIQRepository designationRepository)
        {
            _employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
            _designationRepository = designationRepository;
        }

        // GET: Employee
        public IActionResult Index()
        {
            var employees = _employeeRepository.GetAllEmployees();
            return View(employees);
        }

        // GET: Employee/Create
        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(_departmentRepository.GetAllDepartments(), "DepartmentId", "DepartmentName");
            ViewBag.Designations = new SelectList(_designationRepository.GetAllDesignations(), "DesignationId", "DesignationName");
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EmployeeADOMaster employee)
        {
            if (ModelState.IsValid)
            {
                _employeeRepository.AddEmployee(employee);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = new SelectList(_departmentRepository.GetAllDepartments(), "DepartmentId", "DepartmentName", employee.DepartmentId);
            ViewBag.Designations = new SelectList(_designationRepository.GetAllDesignations(), "DesignationId", "DesignationName", employee.DesignationId);

            return View(employee);
        }

        // GET: Employee/Edit/5
        public IActionResult Edit(int id)
        {
            var employee = _employeeRepository.GetEmployeeById(id);
            if (employee == null)
            {
                return NotFound();
            }

            ViewBag.Departments = new SelectList(_departmentRepository.GetAllDepartments(), "DepartmentId", "DepartmentName", employee.DepartmentId);
            ViewBag.Designations = new SelectList(_designationRepository.GetAllDesignations(), "DesignationId", "DesignationName", employee.DesignationId);

            return View(employee);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, EmployeeADOMaster employee)
        {
            if (id != employee.EmpId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _employeeRepository.UpdateEmployee(employee);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = new SelectList(_departmentRepository.GetAllDepartments(), "DepartmentId", "DepartmentName", employee.DepartmentId);
            ViewBag.Designations = new SelectList(_designationRepository.GetAllDesignations(), "DesignationId", "DesignationName", employee.DesignationId);

            return View(employee);
        }

        // GET: Employee/Delete/5
        public IActionResult Delete(int id)
        {
            var employee = _employeeRepository.GetEmployeeById(id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _employeeRepository.DeleteEmployee(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: Employee/Details/5
        public IActionResult Details(int id)
        {
            var employee = _employeeRepository.GetEmployeeById(id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }
    }
}
