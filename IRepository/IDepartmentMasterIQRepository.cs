using WebApplication2.Models;

namespace WebApplication2.IRepository
{
    public interface IDepartmentMasterIQRepository
    {
        // ✅ Fetch all departments (used in AccountController)
        IEnumerable<DepartmentADOMaster> GetAllDepartments();

        // ✅ Get a single department by ID
        DepartmentADOMaster GetDepartmentById(int id);

        // ✅ Add a new department
        void AddDepartment(DepartmentADOMaster department);

        // ✅ Update an existing department
        void UpdateDepartment(DepartmentADOMaster department);

        // ✅ Delete a department by ID
        void DeleteDepartment(int id);
    }
}
