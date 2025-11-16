using WebApplication2.Models;

namespace WebApplication2.IRepository
{
    public interface IDesignationMasterSPRepository
    {
        IEnumerable<DesignationSPMaster> GetAllDesignations();
        DesignationSPMaster GetDesignationById(int id);
        void AddDesignation(DesignationSPMaster designation);
        void UpdateDesignation(DesignationSPMaster designation);
        void DeleteDesignation(int id);

        List<DesignationSPMaster> GetAllDesignationsUsingDataAdapter();
    }
}
