using Microsoft.EntityFrameworkCore;
using TASK_7.Models;    

namespace TASK_7.DAL
{
    public class AppDbContext : DbContext
    {
       public DbSet<PC> PCs { get; set; }
       public DbSet<ComponentType> ComponentTypes { get; set; }
       public DbSet<Component> Components { get; set; }
       public DbSet<PCComponent> PCComponents { get; set; }

       public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


        }
    }
}
