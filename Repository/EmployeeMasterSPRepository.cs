using WebApplication2.IRepository;
using WebApplication2.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace WebApplication2.Repository
{
    public class EmployeeMasterSPRepository : IEmployeeMasterSPRepository
    {
        private readonly string _connectionString;

        public EmployeeMasterSPRepository(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("ProjectConnectionString");
            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("Connection string 'ProjectConnectionString' not found.");

            _connectionString = connectionString;
        }

        // ---------------- GET ALL EMPLOYEES ----------------
        public IEnumerable<EmployeeSPMaster> GetAllEmployees()
        {
            var employees = new List<EmployeeSPMaster>();
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_GetAllEmployees", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employees.Add(MapEmployeeWithNames(reader));
                        }
                    }
                }
            }
            return employees;
        }

        // ---------------- GET EMPLOYEE BY ID ----------------
        public EmployeeSPMaster GetEmployeeById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("sp_GetEmployeeById", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EmpId", id);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return MapEmployeeWithNames(reader);
                }
            }
            return null;
        }

        // ---------------- GET EMPLOYEE BY EMAIL ----------------
        public EmployeeSPMaster GetEmployeeByEmail(string email)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("sp_GetEmployeeByEmail", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EmailId", email);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return MapEmployeeWithNames(reader);
                }
            }
            return null;
        }

        // ---------------- ADD EMPLOYEE ----------------
        public void AddEmployee(EmployeeSPMaster employee)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("sp_AddEmployee", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddEmployeeParameters(command, employee);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        // ---------------- UPDATE EMPLOYEE ----------------
        public void UpdateEmployee(EmployeeSPMaster employee)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("sp_UpdateEmployee", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EmpId", employee.EmpId);
                AddEmployeeParameters(command, employee);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        // ---------------- DELETE EMPLOYEE ----------------
        public void DeleteEmployee(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("sp_DeleteEmployee", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EmpId", id);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        // ---------------- GET ALL EMPLOYEES USING DATA ADAPTER ----------------
        public List<EmployeeSPMaster> GetAllEmployeesUsingDataAdapter()
        {
            var employees = new List<EmployeeSPMaster>();
            using (var connection = new SqlConnection(_connectionString))
            using (var adapter = new SqlDataAdapter("sp_GetAllEmployees", connection))
            {
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                var dt = new DataTable();
                adapter.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    employees.Add(new EmployeeSPMaster
                    {
                        EmpId = Convert.ToInt32(row["EmpId"]),
                        EmpFirstName = row["EmpFirstName"].ToString(),
                        EmpMiddleName = row["EmpMiddleName"].ToString(),
                        EmpLastName = row["EmpLastName"].ToString(),
                        EmailId = row["EmailId"].ToString(),
                        BirthDate = row["BirthDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(row["BirthDate"]),
                        EmpGender = row["EmpGender"].ToString(),
                        PhoneNumber = row["PhoneNumber"].ToString(),
                        EmployeeAddress = row["EmployeeAddress"].ToString(),
                        Salary = Convert.ToDecimal(row["Salary"]),
                        EmpStatus = Convert.ToBoolean(row["EmpStatus"]),
                        DepartmentId = Convert.ToInt32(row["DepartmentId"]),
                        DesignationId = Convert.ToInt32(row["DesignationId"]),
                        DepartmentName = row["DepartmentName"].ToString(),
                        DesignationName = row["DesignationName"].ToString()
                    });
                }
            }
            return employees;
        }

        // ---------------- PRIVATE HELPERS ----------------
        private void AddEmployeeParameters(SqlCommand command, EmployeeSPMaster employee)
        {
            command.Parameters.AddWithValue("@EmpFirstName", employee.EmpFirstName);
            command.Parameters.AddWithValue("@EmpMiddleName", employee.EmpMiddleName ?? "-");
            command.Parameters.AddWithValue("@EmpLastName", employee.EmpLastName);
            command.Parameters.AddWithValue("@EmailId", employee.EmailId);
            command.Parameters.AddWithValue("@BirthDate", employee.BirthDate ?? DateTime.Now);
            command.Parameters.AddWithValue("@EmpGender", employee.EmpGender ?? "Not Specified");
            command.Parameters.AddWithValue("@PhoneNumber", employee.PhoneNumber ?? "");
            command.Parameters.AddWithValue("@EmployeeAddress", employee.EmployeeAddress ?? "");
            command.Parameters.AddWithValue("@Salary", employee.Salary);
            command.Parameters.AddWithValue("@EmpStatus", employee.EmpStatus);
            command.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);
            command.Parameters.AddWithValue("@DesignationId", employee.DesignationId);
        }

        private EmployeeSPMaster MapEmployeeWithNames(SqlDataReader reader)
        {
            return new EmployeeSPMaster
            {
                EmpId = reader.GetInt32(reader.GetOrdinal("EmpId")),
                EmpFirstName = reader.GetString(reader.GetOrdinal("EmpFirstName")),
                EmpMiddleName = reader.GetString(reader.GetOrdinal("EmpMiddleName")),
                EmpLastName = reader.GetString(reader.GetOrdinal("EmpLastName")),
                EmailId = reader.GetString(reader.GetOrdinal("EmailId")),
                BirthDate = reader.IsDBNull(reader.GetOrdinal("BirthDate")) ? null : reader.GetDateTime(reader.GetOrdinal("BirthDate")),
                EmpGender = reader.GetString(reader.GetOrdinal("EmpGender")),
                PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
                EmployeeAddress = reader.GetString(reader.GetOrdinal("EmployeeAddress")),
                Salary = reader.GetDecimal(reader.GetOrdinal("Salary")),
                EmpStatus = reader.GetBoolean(reader.GetOrdinal("EmpStatus")),
                DepartmentId = reader.GetInt32(reader.GetOrdinal("DepartmentId")),
                DesignationId = reader.GetInt32(reader.GetOrdinal("DesignationId")),
                DepartmentName = reader.IsDBNull(reader.GetOrdinal("DepartmentName")) ? "-" : reader.GetString(reader.GetOrdinal("DepartmentName")),
                DesignationName = reader.IsDBNull(reader.GetOrdinal("DesignationName")) ? "-" : reader.GetString(reader.GetOrdinal("DesignationName"))
            };
        }
    }
}
