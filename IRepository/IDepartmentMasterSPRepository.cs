using WebApplication2.Models;

namespace WebApplication2.IRepository
{
    public interface IDepartmentMasterSPRepository
    {
        IEnumerable<DepartmentSPMaster> GetAllDepartments();
        DepartmentSPMaster GetDepartmentById(int id);
        void AddDepartment(DepartmentSPMaster department);
        void UpdateDepartment(DepartmentSPMaster department);
        void DeleteDepartment(int id);

        List<DepartmentSPMaster> GetAllDepartmentsUsingDataAdapter();
    }
}
