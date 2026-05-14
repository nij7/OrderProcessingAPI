using Microsoft.EntityFrameworkCore;
using OrderProcessingAPI.Models;

namespace OrderProcessingAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders => Set<Order>();
    }
}
