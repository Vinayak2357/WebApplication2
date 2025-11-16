using WebApplication2.DBContext;
using WebApplication2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace WebApplication2.Controllers
{
    public class EmployeeEFController : Controller
    {
        private readonly ApplicationDBContext _dbContext;

        public EmployeeEFController(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        // 🧾 GET: List all employees
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var employees = await _dbContext.EmployeeEFMasters
                .Include(e => e.DepartmentEFMaster)
                .Include(e => e.DesignationEFMaster)
                .ToListAsync();

            return View(employees);
        }

        // 🆕 GET: Create form
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // ✅ Create SelectLists for dropdowns
            ViewBag.Departments = await _dbContext.DepartmentEFMasters
                .Select(d => new SelectListItem
                {
                    Value = d.DepartmentId.ToString(),
                    Text = d.DepartmentName
                })
                .ToListAsync();

            ViewBag.Designations = await _dbContext.DesignationEFMasters
                .Select(des => new SelectListItem
                {
                    Value = des.DesignationId.ToString(),
                    Text = des.DesignationName
                })
                .ToListAsync();

            return View();
        }

        // 🆕 POST: Create employee
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeEFMaster employee)
        {
            if (ModelState.IsValid)
            {
                await _dbContext.EmployeeEFMasters.AddAsync(employee);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Refill dropdowns if validation fails
            await PopulateDropdowns();
            return View(employee);
        }

        // ✏️ GET: Edit employee
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _dbContext.EmployeeEFMasters.FindAsync(id);
            if (employee == null) return NotFound();

            await PopulateDropdowns(employee.DepartmentId, employee.DesignationId);
            return View(employee);
        }

        // ✏️ POST: Save edited employee
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeEFMaster employee)
        {
            if (id != employee.EmpId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _dbContext.EmployeeEFMasters.Update(employee);
                    await _dbContext.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_dbContext.EmployeeEFMasters.Any(e => e.EmpId == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            await PopulateDropdowns(employee.DepartmentId, employee.DesignationId);
            return View(employee);
        }

        // ❌ GET: Delete confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _dbContext.EmployeeEFMasters
                .Include(e => e.DepartmentEFMaster)
                .Include(e => e.DesignationEFMaster)
                .FirstOrDefaultAsync(e => e.EmpId == id);

            if (employee == null) return NotFound();
            return View(employee);
        }

        // ❌ POST: Perform delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _dbContext.EmployeeEFMasters.FindAsync(id);
            if (employee != null)
            {
                _dbContext.EmployeeEFMasters.Remove(employee);
                await _dbContext.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // 👁️ DETAILS
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var employee = await _dbContext.EmployeeEFMasters
                .Include(e => e.DepartmentEFMaster)
                .Include(e => e.DesignationEFMaster)
                .FirstOrDefaultAsync(e => e.EmpId == id);

            if (employee == null) return NotFound();
            return View(employee);
        }

        // 🔁 Helper method to populate dropdowns for Create/Edit reuse
        private async Task PopulateDropdowns(int? selectedDepartment = null, int? selectedDesignation = null)
        {
            ViewBag.Departments = new SelectList(
                await _dbContext.DepartmentEFMasters.ToListAsync(),
                "DepartmentId",
                "DepartmentName",
                selectedDepartment
            );

            ViewBag.Designations = new SelectList(
                await _dbContext.DesignationEFMasters.ToListAsync(),
                "DesignationId",
                "DesignationName",
                selectedDesignation
            );
        }
    }
}
