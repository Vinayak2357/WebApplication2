using WebApplication2.Models;

namespace WebApplication2.IRepository
{
    public interface IEmployeeMasterIQRepository
    {
        IEnumerable<EmployeeADOMaster> GetAllEmployees();
         
        EmployeeADOMaster GetEmployeeById(int id);
        void AddEmployee(EmployeeADOMaster employee);
        
        void UpdateEmployee(EmployeeADOMaster employee);
        void DeleteEmployee(int id);

        EmployeeADOMaster GetEmployeeByEmail(string email);



    }
}
