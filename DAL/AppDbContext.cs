using Microsoft.EntityFrameworkCore;
using TASK_7.Models;    

namespace TASK_7.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
        public DbSet<PC> PCs { get; set; }
       public DbSet<ComponentType> ComponentTypes { get; set; }
       public DbSet<Component> Components { get; set; }
       public DbSet<PCComponent> PCComponents { get; set; }

       public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PCComponent>().HasKey(pcc => new { pcc.PCId, pcc.ComponentCode});

            modelBuilder.Entity<ComponentType>().HasData(
                new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Central Processing Unit"},
                new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Processing Unit"},
                new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Random Access Memory"}
            );

            modelBuilder.Entity<ComponentManufacturer>().HasData(
                new ComponentManufacturer { Id = 1, Abbreviation = "Intel", FullName = "Intel Corporation", FoundationDate = new DateOnly(1968, 7, 18)},
                new ComponentManufacturer { Id = 2, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateOnly(1969,5,1)},
                new ComponentManufacturer { Id = 3, Abbreviation = "NVIDIA", FullName = "NVIDIA Corporation", FoundationDate = new DateOnly(1993, 4, 5)}
            );

            modelBuilder.Entity<Component>().HasData(
                new Component { Code = "I9-13900K ", Name = "Intel Core i9-13900K", Description = "High-end desktop CPU", ComponentManufacturersId = 1, ComponentTypesId = 1 },
                new Component { Code = "RX7900XTX ", Name = "AMD Radeon RX 7900 XTX", Description = "Top-tier AMD GPU", ComponentManufacturersId = 2, ComponentTypesId = 2 },
                new Component { Code = "DDR5-32GB ", Name = "32GB DDR5 RAM Kit", Description = "High-speed DDR5 memory", ComponentManufacturersId = 2, ComponentTypesId = 3 }
            );

            modelBuilder.Entity<PC>().HasData(
                new PC { Id = 1, Name = "Gaming Beast X", Weight = 12.5f, Warranty = 36, CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0), Stock = 5 },
                new PC { Id = 2, Name = "Office Mini Pro", Weight = 4.2f, Warranty = 24, CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0), Stock = 12 },
                new PC { Id = 3, Name = "Workstation Ultra", Weight = 18.0f, Warranty = 48, CreatedAt = new DateTime(2026, 3, 1, 10, 0, 0), Stock = 3 }
            );

            modelBuilder.Entity<PCComponent>().HasData(
                new PCComponent { PCId = 1, ComponentCode = "I9-13900K ", Amount = 1 },
                new PCComponent { PCId = 1, ComponentCode = "RX7900XTX ", Amount = 2 },
                new PCComponent { PCId = 2, ComponentCode = "DDR5-32GB ", Amount = 1 },
                new PCComponent { PCId = 3, ComponentCode = "I9-13900K ", Amount = 2 },
                new PCComponent { PCId = 3, ComponentCode = "RX7900XTX ", Amount = 1 }
            );
        }
    }
}
