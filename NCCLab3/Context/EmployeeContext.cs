using Microsoft.EntityFrameworkCore;

namespace NCCLab3.Models
{
    public class EmployeeContext : DbContext
    {
        public DbSet<EmployeeDepartmentModel> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Connection string with TrustServerCertificate
            optionsBuilder.UseSqlServer(
                "Server=RAMAN\\SQLEXPRESS;Database=ncc_lab;Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}