using WebApplication2.Models;
using WebApplication2.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    public class DesignationIQController : Controller
    {
        private readonly IDesignationMasterIQRepository _designationRepository;

        public DesignationIQController(IDesignationMasterIQRepository designationRepository)
        {
            _designationRepository = designationRepository;
        }

        // GET: DesignationIQ
        public IActionResult Index()
        {
            var designations = _designationRepository.GetAllDesignations();
            return View(designations);
        }

        // ✅ NEW — GET: DesignationIQ/Details/5
        public IActionResult Details(int id)
        {
            var designation = _designationRepository.GetDesignationById(id);

            if (designation == null)
            {
                // Instead of 404, show a friendly “Record Not Found” message
                return View((DesignationADOMaster?)null);
            }

            return View(designation);
        }

        // GET: DesignationIQ/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DesignationIQ/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DesignationADOMaster designation)
        {
            if (ModelState.IsValid)
            {
                _designationRepository.AddDesignation(designation);
                return RedirectToAction(nameof(Index));
            }
            return View(designation);
        }

        // GET: DesignationIQ/Edit/5
        public IActionResult Edit(int id)
        {
            var designation = _designationRepository.GetDesignationById(id);
            if (designation == null)
            {
                return NotFound();
            }
            return View(designation);
        }

        // POST: DesignationIQ/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DesignationADOMaster designation)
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

        // GET: DesignationIQ/Delete/5
        public IActionResult Delete(int id)
        {
            var designation = _designationRepository.GetDesignationById(id);
            if (designation == null)
            {
                return NotFound();
            }
            return View(designation);
        }

        // POST: DesignationIQ/Delete/5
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
