using WebApplication2.IRepository;
using WebApplication2.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace WebApplication2.Repository
{
    public class DepartmentMasterSPRepository : IDepartmentMasterSPRepository
    {
        private readonly string _connectionString;

        public DepartmentMasterSPRepository(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("ProjectConnectionString");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'ProjectConnectionString' not found.");
            }
            _connectionString = connectionString;
        }

        // 1️⃣ Get All Departments
        public IEnumerable<DepartmentSPMaster> GetAllDepartments()
        {
            var departments = new List<DepartmentSPMaster>();
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_GetAllDepartments", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            departments.Add(new DepartmentSPMaster
                            {
                                DepartmentId = Convert.ToInt32(reader["DepartmentId"]),
                                DepartmentName = reader["DepartmentName"].ToString()
                            });
                        }
                    }
                }
            }
            return departments;
        }

        // 2️⃣ Add Department
        public void AddDepartment(DepartmentSPMaster department)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_AddDepartment", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DepartmentName", department.DepartmentName);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // 3️⃣ Get Department By ID
        public DepartmentSPMaster GetDepartmentById(int id)
        {
            DepartmentSPMaster department = null;
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_GetDepartmentById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DepartmentId", id);
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            department = new DepartmentSPMaster
                            {
                                DepartmentId = Convert.ToInt32(reader["DepartmentId"]),
                                DepartmentName = reader["DepartmentName"].ToString()
                            };
                        }
                    }
                }
            }
            return department;
        }

        // 4️⃣ Update Department
        public void UpdateDepartment(DepartmentSPMaster department)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_UpdateDepartment", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DepartmentId", department.DepartmentId);
                    command.Parameters.AddWithValue("@DepartmentName", department.DepartmentName);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // 5️⃣ Delete Department
        public void DeleteDepartment(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_DeleteDepartment", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DepartmentId", id);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // 6️⃣ Optional: Using DataAdapter (also via SP)
        public List<DepartmentSPMaster> GetAllDepartmentsUsingDataAdapter()
        {
            var departments = new List<DepartmentSPMaster>();
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var adapter = new SqlDataAdapter("sp_GetAllDepartments", connection))
                {
                    adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    var dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    foreach (DataRow row in dataTable.Rows)
                    {
                        departments.Add(new DepartmentSPMaster
                        {
                            DepartmentId = Convert.ToInt32(row["DepartmentId"]),
                            DepartmentName = row["DepartmentName"].ToString()
                        });
                    }
                }
            }
            return departments;
        }
    }
}
