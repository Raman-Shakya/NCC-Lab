using Microsoft.EntityFrameworkCore;
using NCCLab3.Controllers;

namespace NCCLab3.Models
{
    public class ContactContext : DbContext
    {
        public DbSet<Contacts> ContactEF { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Contacts>()
                .ToTable("ContactTable"); // Set custom table name
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Connection string with TrustServerCertificate
            optionsBuilder.UseSqlServer(
                "Server=RAMAN\\SQLEXPRESS;Database=ncc_lab;Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}