using WebApplication2.IRepository;
using WebApplication2.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace WebApplication2.Repository
{
    public class EmployeeMasterIQRepository : IEmployeeMasterIQRepository
    {
        private readonly string _connectionString;

        public EmployeeMasterIQRepository(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("ProjectConnectionString");
            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("Connection string 'ProjectConnectionString' not found.");

            _connectionString = connectionString;
        }

        // ---------------- GET ALL EMPLOYEES WITH DEPARTMENT & DESIGNATION ----------------
        public IEnumerable<EmployeeADOMaster> GetAllEmployees()
        {
            var employees = new List<EmployeeADOMaster>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT e.*, 
                           d.DepartmentName, 
                           g.DesignationName
                    FROM EmployeeADOMaster e
                    LEFT JOIN DepartmentADOMaster d ON e.DepartmentId = d.DepartmentId
                    LEFT JOIN DesignationADOMaster g ON e.DesignationId = g.DesignationId
                    ORDER BY e.EmpId DESC";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employees.Add(MapEmployeeWithJoin(reader));
                    }
                }
            }

            return employees;
        }

        // ---------------- GET EMPLOYEE BY ID ----------------
        public EmployeeADOMaster GetEmployeeById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT e.*, 
                           d.DepartmentName, 
                           g.DesignationName
                    FROM EmployeeADOMaster e
                    LEFT JOIN DepartmentADOMaster d ON e.DepartmentId = d.DepartmentId
                    LEFT JOIN DesignationADOMaster g ON e.DesignationId = g.DesignationId
                    WHERE e.EmpId = @EmpId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EmpId", id);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapEmployeeWithJoin(reader);
                    }
                }
            }
            return null;
        }

        // ---------------- ADD EMPLOYEE ----------------
        public void AddEmployee(EmployeeADOMaster employee)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(@"
                    INSERT INTO EmployeeADOMaster 
                    (EmpFirstName, EmpMiddleName, EmpLastName, EmailId, BirthDate, EmpGender, PhoneNumber, 
                     EmployeeAddress, Salary, EmpStatus, DepartmentId, DesignationId)
                    VALUES
                    (@FirstName, @MiddleName, @LastName, @EmailId, @BirthDate, @Gender, @PhoneNumber, 
                     @Address, @Salary, @EmpStatus, @DepartmentId, @DesignationId)", connection))
                {
                    command.Parameters.AddWithValue("@FirstName", employee.EmpFirstName);
                    command.Parameters.AddWithValue("@MiddleName", employee.EmpMiddleName ?? "");
                    command.Parameters.AddWithValue("@LastName", employee.EmpLastName);
                    command.Parameters.AddWithValue("@EmailId", employee.EmailId);
                    command.Parameters.AddWithValue("@BirthDate", employee.BirthDate ?? DateTime.Now);
                    command.Parameters.AddWithValue("@Gender", employee.EmpGender ?? "Not Specified");
                    command.Parameters.AddWithValue("@PhoneNumber", employee.PhoneNumber ?? "");
                    command.Parameters.AddWithValue("@Address", employee.EmployeeAddress ?? "");
                    command.Parameters.AddWithValue("@Salary", employee.Salary);
                    command.Parameters.AddWithValue("@EmpStatus", employee.EmpStatus);
                    command.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);
                    command.Parameters.AddWithValue("@DesignationId", employee.DesignationId);

                    command.ExecuteNonQuery();
                }
            }
        }

        // ---------------- UPDATE EMPLOYEE ----------------
        public void UpdateEmployee(EmployeeADOMaster employee)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand(@"
                    UPDATE EmployeeADOMaster SET
                        EmpFirstName = @FirstName,
                        EmpMiddleName = @MiddleName,
                        EmpLastName = @LastName,
                        EmailId = @EmailId,
                        BirthDate = @BirthDate,
                        EmpGender = @Gender,
                        PhoneNumber = @PhoneNumber,
                        EmployeeAddress = @Address,
                        Salary = @Salary,
                        EmpStatus = @EmpStatus,
                        DepartmentId = @DepartmentId,
                        DesignationId = @DesignationId
                    WHERE EmpId = @EmpId", connection))
                {
                    command.Parameters.AddWithValue("@EmpId", employee.EmpId);
                    command.Parameters.AddWithValue("@FirstName", employee.EmpFirstName);
                    command.Parameters.AddWithValue("@MiddleName", employee.EmpMiddleName ?? "");
                    command.Parameters.AddWithValue("@LastName", employee.EmpLastName);
                    command.Parameters.AddWithValue("@EmailId", employee.EmailId);
                    command.Parameters.AddWithValue("@BirthDate", employee.BirthDate ?? DateTime.Now);
                    command.Parameters.AddWithValue("@Gender", employee.EmpGender ?? "Not Specified");
                    command.Parameters.AddWithValue("@PhoneNumber", employee.PhoneNumber ?? "");
                    command.Parameters.AddWithValue("@Address", employee.EmployeeAddress ?? "");
                    command.Parameters.AddWithValue("@Salary", employee.Salary);
                    command.Parameters.AddWithValue("@EmpStatus", employee.EmpStatus);
                    command.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);
                    command.Parameters.AddWithValue("@DesignationId", employee.DesignationId);

                    command.ExecuteNonQuery();
                }
            }
        }

        // ---------------- DELETE EMPLOYEE ----------------
        public void DeleteEmployee(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand("DELETE FROM EmployeeADOMaster WHERE EmpId = @EmpId", connection))
                {
                    command.Parameters.AddWithValue("@EmpId", id);
                    command.ExecuteNonQuery();
                }
            }
        }
        // ---------------- GET EMPLOYEE BY EMAIL ----------------
        public EmployeeADOMaster GetEmployeeByEmail(string email)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string query = @"
            SELECT e.*, 
                   d.DepartmentName, 
                   g.DesignationName
            FROM EmployeeADOMaster e
            LEFT JOIN DepartmentADOMaster d ON e.DepartmentId = d.DepartmentId
            LEFT JOIN DesignationADOMaster g ON e.DesignationId = g.DesignationId
            WHERE e.EmailId = @EmailId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EmailId", email);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapEmployeeWithJoin(reader);
                    }
                }
            }

            return null;
        }


        // ---------------- MAP EMPLOYEE (WITH JOIN) ----------------
        private EmployeeADOMaster MapEmployeeWithJoin(SqlDataReader reader)
        {
            return new EmployeeADOMaster
            {
                EmpId = Convert.ToInt32(reader["EmpId"]),
                EmpFirstName = reader["EmpFirstName"].ToString(),
                EmpMiddleName = reader["EmpMiddleName"].ToString(),
                EmpLastName = reader["EmpLastName"].ToString(),
                EmailId = reader["EmailId"].ToString(),
                BirthDate = reader["BirthDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["BirthDate"]),
                EmpGender = reader["EmpGender"].ToString(),
                PhoneNumber = reader["PhoneNumber"].ToString(),
                EmployeeAddress = reader["EmployeeAddress"].ToString(),
                Salary = Convert.ToDecimal(reader["Salary"]),
                EmpStatus = Convert.ToBoolean(reader["EmpStatus"]),
                DepartmentId = reader["DepartmentId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DepartmentId"]),
                DesignationId = reader["DesignationId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DesignationId"]),
                DepartmentName = reader["DepartmentName"] == DBNull.Value ? "" : reader["DepartmentName"].ToString(),
                DesignationName = reader["DesignationName"] == DBNull.Value ? "" : reader["DesignationName"].ToString()
            };
        }
    }
}
