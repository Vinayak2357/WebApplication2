using WebApplication2.Models;
using WebApplication2.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    public class DesignationSPController : Controller
    {
        private readonly IDesignationMasterSPRepository _designationRepository;

        public DesignationSPController(IDesignationMasterSPRepository designationRepository)
        {
            _designationRepository = designationRepository;
        }

        // GET: DesignationSP
        public IActionResult Index()
        {
            var designations = _designationRepository.GetAllDesignations();
            return View(designations);
        }

        // GET: DesignationSP/Details/5
        public IActionResult Details(int id)
        {
            var designation = _designationRepository.GetDesignationById(id);
            if (designation == null)
            {
                return NotFound();
            }
            return View(designation);
        }

        // GET: DesignationSP/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DesignationSP/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DesignationSPMaster designation)
        {
            if (ModelState.IsValid)
            {
                _designationRepository.AddDesignation(designation);
                return RedirectToAction(nameof(Index));
            }
            return View(designation);
        }

        // GET: DesignationSP/Edit/5
        public IActionResult Edit(int id)
        {
            var designation = _designationRepository.GetDesignationById(id);
            if (designation == null)
            {
                return NotFound();
            }
            return View(designation);
        }

        // POST: DesignationSP/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DesignationSPMaster designation)
        {
            if (id != designation.DesignationId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _designationRepository.UpdateDesignation(designation);
                return RedirectToAction(nameof(Index));
            }
            return View(designation);
        }

        // GET: DesignationSP/Delete/5
        public IActionResult Delete(int id)
        {
            var designation = _designationRepository.GetDesignationById(id);
            if (designation == null)
            {
                return NotFound();
            }
            return View(designation);
        }

        // POST: DesignationSP/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _designationRepository.DeleteDesignation(id);
                TempData["SuccessMessage"] = "Designation deleted successfully.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message; // Custom FK message
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred while deleting the designation.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
