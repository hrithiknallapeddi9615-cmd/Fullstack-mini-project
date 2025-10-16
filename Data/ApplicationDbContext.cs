using FormMVCProject.Models;
using Microsoft.EntityFrameworkCore;
namespace FormMVCProject.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options)
            : base(options) { }
        public DbSet<Register>Registers{get;set;}
    }
}
