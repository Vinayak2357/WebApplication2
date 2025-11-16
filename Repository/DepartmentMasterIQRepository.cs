using WebApplication2.IRepository;
using WebApplication2.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace WebApplication2.Repository
{
    public class DepartmentMasterIQRepository : IDepartmentMasterIQRepository
    {
        private readonly string _connectionString;

        public DepartmentMasterIQRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ProjectConnectionString")
                ?? throw new InvalidOperationException("Connection string 'ProjectConnectionString' not found.");
        }

        // ✅ Used by AccountController to fetch default Department dynamically
        public IEnumerable<DepartmentADOMaster> GetAllDepartments()
        {
            var departments = new List<DepartmentADOMaster>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("SELECT DepartmentId, DepartmentName FROM DepartmentADOMaster", connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                departments.Add(new DepartmentADOMaster
                {
                    DepartmentId = reader.GetInt32(0),
                    DepartmentName = reader.GetString(1)
                });
            }

            return departments;
        }

        public DepartmentADOMaster GetDepartmentById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "SELECT DepartmentId, DepartmentName FROM DepartmentADOMaster WHERE DepartmentId = @DepartmentId",
                connection
            );

            command.Parameters.AddWithValue("@DepartmentId", id);
            connection.Open();

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new DepartmentADOMaster
                {
                    DepartmentId = reader.GetInt32(0),
                    DepartmentName = reader.GetString(1)
                };
            }

            return null;
        }

        public void AddDepartment(DepartmentADOMaster department)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "INSERT INTO DepartmentADOMaster (DepartmentName) VALUES (@DepartmentName)",
                connection
            );

            command.Parameters.AddWithValue("@DepartmentName", department.DepartmentName);
            connection.Open();
            command.ExecuteNonQuery();
        }

        public void UpdateDepartment(DepartmentADOMaster department)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "UPDATE DepartmentADOMaster SET DepartmentName = @DepartmentName WHERE DepartmentId = @DepartmentId",
                connection
            );

            command.Parameters.AddWithValue("@DepartmentName", department.DepartmentName);
            command.Parameters.AddWithValue("@DepartmentId", department.DepartmentId);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void DeleteDepartment(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "DELETE FROM DepartmentADOMaster WHERE DepartmentId = @DepartmentId",
                connection
            );

            command.Parameters.AddWithValue("@DepartmentId", id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        // ❕ Optional: keep only if used elsewhere
        public List<DepartmentADOMaster> GetAllDepartmentsUsingDataAdapter()
        {
            var departments = new List<DepartmentADOMaster>();

            using var connection = new SqlConnection(_connectionString);
            using var adapter = new SqlDataAdapter("SELECT DepartmentId, DepartmentName FROM DepartmentADOMaster", connection);

            var dataTable = new DataTable();
            adapter.Fill(dataTable);

            foreach (DataRow row in dataTable.Rows)
            {
                departments.Add(new DepartmentADOMaster
                {
                    DepartmentId = Convert.ToInt32(row["DepartmentId"]),
                    DepartmentName = row["DepartmentName"].ToString()
                });
            }

            return departments;
        }
    }
}
