using WebApplication2.DBContext;
using WebApplication2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Controllers
{
    public class DesignationEFController : Controller
    {
        private readonly ApplicationDBContext _dbContext;

        public DesignationEFController(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var designations =  await _dbContext.DesignationEFMasters.ToListAsync();
            return View(designations);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(DesignationEFMaster designationMaster)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            await _dbContext.DesignationEFMasters.AddAsync(designationMaster);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var designation =  await _dbContext.DesignationEFMasters.Where(d=>d.DesignationId == id).FirstOrDefaultAsync();
            if (designation != null)
            {
                return View(designation);
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Edit(DesignationEFMaster designationMaster)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            _dbContext.DesignationEFMasters.Update(designationMaster);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if(id <= 0)
            {
                return BadRequest();
            }
            var designation = await _dbContext.DesignationEFMasters.Where(d=> d.DesignationId==id).FirstOrDefaultAsync();

            if (designation != null)
            {
                return View(designation);
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            var designation =  await _dbContext.DesignationEFMasters.Where(d=>d.DesignationId==id).FirstOrDefaultAsync();
            if (designation != null)
            {
                return View(designation);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int? id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            var designation = await _dbContext.DesignationEFMasters.FindAsync(id);
            if (designation != null)
            {
                _dbContext.DesignationEFMasters.Remove(designation);
                await _dbContext.SaveChangesAsync();                
            }
            return RedirectToAction("Index");
        }

    }
}
