using WebApplication2.Models;

namespace WebApplication2.IRepository
{
    public interface IDesignationMasterIQRepository
    {
        // ✅ Fetch all designations (used in AccountController)
        IEnumerable<DesignationADOMaster> GetAllDesignations();

        // ✅ Get a single designation by ID
        DesignationADOMaster GetDesignationById(int id);

        // ✅ Add a new designation
        void AddDesignation(DesignationADOMaster designation);

        // ✅ Update an existing designation
        void UpdateDesignation(DesignationADOMaster designation);

        // ✅ Delete a designation by ID
        void DeleteDesignation(int id);
    }
}
