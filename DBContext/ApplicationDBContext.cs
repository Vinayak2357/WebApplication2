using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // <-- Use ASP.NET Core Identity

namespace WebApplication2.DBContext
{
    public class ApplicationDBContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }

        public DbSet<EmployeeEFMaster>? EmployeeEFMasters { get; set; }
        public DbSet<DepartmentEFMaster>? DepartmentEFMasters { get; set; }
        public DbSet<DesignationEFMaster>? DesignationEFMasters { get; set; }
    }
}
