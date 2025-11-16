using WebApplication2.Models;

namespace WebApplication2.IRepository
{
    public interface IEmployeeMasterSPRepository
    {
        IEnumerable<EmployeeSPMaster> GetAllEmployees();
         
        EmployeeSPMaster GetEmployeeById(int id);
        void AddEmployee(EmployeeSPMaster employee);
        
        void UpdateEmployee(EmployeeSPMaster employee);
        void DeleteEmployee(int id);

        List<EmployeeSPMaster> GetAllEmployeesUsingDataAdapter();
        EmployeeSPMaster GetEmployeeByEmail(string email);
    }
}
