using System.Data.Entity;
using EmployeeApi.Models;
namespace EmployeeApi.Data
{
    public class EmployeeContext : DbContext
    {
        public EmployeeContext() : base("EmployeeContext") { }
        public DbSet<Employee> Employees { get; set; }
    }
}
