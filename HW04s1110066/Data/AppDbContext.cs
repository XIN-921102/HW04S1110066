using HW04S1110066.Models;
using Microsoft.EntityFrameworkCore;

namespace HW04S1110066.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Food> Foods => Set<Food>();
    }
}
