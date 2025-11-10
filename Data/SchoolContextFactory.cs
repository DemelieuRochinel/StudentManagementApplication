using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StudentManagementApp.Data
{
    public class SchoolContextFactory : IDesignTimeDbContextFactory<SchoolContext>
    {
        public SchoolContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SchoolContext>();
            optionsBuilder.UseSqlServer("Server=LEKEUGO_PC\\SQLEXPRESS;Database=SchoolDB;Integrated Security=true;TrustServerCertificate=true");

            return new SchoolContext(optionsBuilder.Options);
        }
    }
}