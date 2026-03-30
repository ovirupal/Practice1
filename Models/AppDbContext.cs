using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Practice1.Models
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
      
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { }


        public DbSet<Employee> employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Essential for IdentityDbContext to map its own tables!
            base.OnModelCreating(modelBuilder);

            // Grab all foreign keys across all entities and set behavior to Restrict
            var foreignKeys = modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys());

            foreach (var foreignKey in foreignKeys)
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // While there isn't a single 'DeleteBehavior' bulk switch yet, 
            // this method is where future .NET 10 global conventions live.
            base.ConfigureConventions(configurationBuilder);
        }
    }
}
