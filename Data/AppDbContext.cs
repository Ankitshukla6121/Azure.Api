using Api.Curd.Basic.Model;
using Microsoft.EntityFrameworkCore;

namespace Api.Curd.Basic.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
          : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
