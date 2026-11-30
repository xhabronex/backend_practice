using Microsoft.EntityFrameworkCore;
using TestProject.Item;
namespace TestProject.Item
{
    public class dbContext : DbContext
    {
        public dbContext(DbContextOptions<dbContext> options) : base(options)
        {

        }
        public DbSet<testItem> Users {  get; set; }
    }
}
