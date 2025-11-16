using WebApplication2.DBContext;
using WebApplication2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace WebApplication2.Controllers
{
    public class DepartmentEFController : Controller
    {
        private readonly ApplicationDBContext _dbContext;

        public DepartmentEFController(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: DepartmentEF
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var departments = await _dbContext.DepartmentEFMasters.ToListAsync();
            return View(departments);
        }

        // GET: DepartmentEF/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var department = await _dbContext.DepartmentEFMasters
                .FirstOrDefaultAsync(m => m.DepartmentId == id);

            if (department == null)
            {
                // Instead of a blank 404, return a friendly message page
                ViewBag.ErrorMessage = $"Department with ID {id} was not found.";
                return View("NotFound");  // Custom view for record not found
            }

            return View(department);
        }

        // GET: DepartmentEF/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: DepartmentEF/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DepartmentEFMaster department)
        {
            if (ModelState.IsValid)
            {
                await _dbContext.DepartmentEFMasters.AddAsync(department);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(department);
        }

        // GET: DepartmentEF/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var department = await _dbContext.DepartmentEFMasters.FindAsync(id);

            if (department == null)
            {
                ViewBag.ErrorMessage = $"Department with ID {id} was not found.";
                return View("NotFound");
            }

            return View(department);
        }

        // POST: DepartmentEF/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DepartmentEFMaster department)
        {
            if (id != department.DepartmentId)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _dbContext.Update(department);
                    await _dbContext.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_dbContext.DepartmentEFMasters.Any(e => e.DepartmentId == id))
                    {
                        ViewBag.ErrorMessage = $"Department with ID {id} was not found.";
                        return View("NotFound");
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(department);
        }

        // GET: DepartmentEF/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var department = await _dbContext.DepartmentEFMasters
                .FirstOrDefaultAsync(m => m.DepartmentId == id);

            if (department == null)
            {
                ViewBag.ErrorMessage = $"Department with ID {id} was not found.";
                return View("NotFound");
            }

            return View(department);
        }

        // POST: DepartmentEF/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var department = await _dbContext.DepartmentEFMasters.FindAsync(id);

            if (department != null)
            {
                _dbContext.DepartmentEFMasters.Remove(department);
                await _dbContext.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
