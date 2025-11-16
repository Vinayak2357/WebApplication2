using WebApplication2.IRepository;
using WebApplication2.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace WebApplication2.Repository
{
    public class DesignationMasterSPRepository : IDesignationMasterSPRepository
    {
        private readonly string _connectionString;

        public DesignationMasterSPRepository(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("ProjectConnectionString");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'ProjectConnectionString' not found.");
            }
            _connectionString = connectionString;
        }

        // 1️⃣ Get All Designations
        public IEnumerable<DesignationSPMaster> GetAllDesignations()
        {
            var designations = new List<DesignationSPMaster>();
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_GetAllDesignations", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            designations.Add(new DesignationSPMaster
                            {
                                DesignationId = Convert.ToInt32(reader["DesignationId"]),
                                DesignationName = reader["DesignationName"].ToString()
                            });
                        }
                    }
                }
            }
            return designations;
        }

        // 2️⃣ Add Designation
        public void AddDesignation(DesignationSPMaster designation)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_AddDesignation", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DesignationName", designation.DesignationName);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // 3️⃣ Get Designation By ID
        public DesignationSPMaster GetDesignationById(int id)
        {
            DesignationSPMaster designation = null;
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_GetDesignationById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DesignationId", id);
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            designation = new DesignationSPMaster
                            {
                                DesignationId = Convert.ToInt32(reader["DesignationId"]),
                                DesignationName = reader["DesignationName"].ToString()
                            };
                        }
                    }
                }
            }
            return designation;
        }

        // 4️⃣ Update Designation
        public void UpdateDesignation(DesignationSPMaster designation)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_UpdateDesignation", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DesignationId", designation.DesignationId);
                    command.Parameters.AddWithValue("@DesignationName", designation.DesignationName);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // 5️⃣ Delete Designation
        public void DeleteDesignation(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_DeleteDesignation", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DesignationId", id);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // 6️⃣ Optional: Using DataAdapter (via SP)
        public List<DesignationSPMaster> GetAllDesignationsUsingDataAdapter()
        {
            var designations = new List<DesignationSPMaster>();
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var adapter = new SqlDataAdapter("sp_GetAllDesignations", connection))
                {
                    adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    var dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    foreach (DataRow row in dataTable.Rows)
                    {
                        designations.Add(new DesignationSPMaster
                        {
                            DesignationId = Convert.ToInt32(row["DesignationId"]),
                            DesignationName = row["DesignationName"].ToString()
                        });
                    }
                }
            }
            return designations;
        }
    }
}
