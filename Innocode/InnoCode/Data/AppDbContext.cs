using InnoCode.Models.Configurations;
using InnoCode.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoCode.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<New> News { get; set; }
        public DbSet<SchoolInfo> SchoolInfoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new NewConfiguration());
            modelBuilder.ApplyConfiguration(new SchoolConfiguration());
        }
    }
}
