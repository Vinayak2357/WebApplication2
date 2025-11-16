using WebApplication2.IRepository;
using WebApplication2.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace WebApplication2.Repository
{
    public class DesignationMasterIQRepository : IDesignationMasterIQRepository
    {
        private readonly string _connectionString;

        public DesignationMasterIQRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ProjectConnectionString")
                ?? throw new InvalidOperationException("Connection string 'ProjectConnectionString' not found.");
        }

        // ✅ Used by AccountController to fetch default Designation dynamically
        public IEnumerable<DesignationADOMaster> GetAllDesignations()
        {
            var designations = new List<DesignationADOMaster>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("SELECT DesignationId, DesignationName FROM DesignationADOMaster", connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                designations.Add(new DesignationADOMaster
                {
                    DesignationId = reader.GetInt32(0),
                    DesignationName = reader.GetString(1)
                });
            }

            return designations;
        }

        public DesignationADOMaster GetDesignationById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "SELECT DesignationId, DesignationName FROM DesignationADOMaster WHERE DesignationId = @DesignationId",
                connection
            );

            command.Parameters.AddWithValue("@DesignationId", id);
            connection.Open();

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new DesignationADOMaster
                {
                    DesignationId = reader.GetInt32(0),
                    DesignationName = reader.GetString(1)
                };
            }

            return null;
        }

        public void AddDesignation(DesignationADOMaster designation)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "INSERT INTO DesignationADOMaster (DesignationName) VALUES (@DesignationName)",
                connection
            );

            command.Parameters.AddWithValue("@DesignationName", designation.DesignationName);
            connection.Open();
            command.ExecuteNonQuery();
        }

        public void UpdateDesignation(DesignationADOMaster designation)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "UPDATE DesignationADOMaster SET DesignationName = @DesignationName WHERE DesignationId = @DesignationId",
                connection
            );

            command.Parameters.AddWithValue("@DesignationName", designation.DesignationName);
            command.Parameters.AddWithValue("@DesignationId", designation.DesignationId);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void DeleteDesignation(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "DELETE FROM DesignationADOMaster WHERE DesignationId = @DesignationId",
                connection
            );

            command.Parameters.AddWithValue("@DesignationId", id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        // ❕ Optional — keep only if other parts of the project still use DataAdapter
        public List<DesignationADOMaster> GetAllDesignationsUsingDataAdapter()
        {
            var designations = new List<DesignationADOMaster>();

            using var connection = new SqlConnection(_connectionString);
            using var adapter = new SqlDataAdapter("SELECT DesignationId, DesignationName FROM DesignationADOMaster", connection);

            var dataTable = new DataTable();
            adapter.Fill(dataTable);

            foreach (DataRow row in dataTable.Rows)
            {
                designations.Add(new DesignationADOMaster
                {
                    DesignationId = Convert.ToInt32(row["DesignationId"]),
                    DesignationName = row["DesignationName"].ToString()
                });
            }

            return designations;
        }
    }
}
