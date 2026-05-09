using APBD_cw10.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD_cw10.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Pc> PCs { get; set; }
    public DbSet<PcComponent> PcComponents { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pc>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Name).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<ComponentType>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Abbreviation).IsRequired().HasMaxLength(30);
            e.Property(p => p.Name).IsRequired().HasMaxLength(150);
        });

        modelBuilder.Entity<ComponentManufacturer>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.Abbreviation).IsRequired().HasMaxLength(30);
            e.Property(m => m.FullName).IsRequired().HasMaxLength(300);
        });

        modelBuilder.Entity<Component>(e =>
        {
            e.HasKey(c => c.Code);
            e.Property(c => c.Code).HasColumnType("char(10)");
            e.Property(c => c.Name).IsRequired().HasMaxLength(300);
            e.Property(c => c.Description).HasColumnType("nvarchar(max)");

            e.HasOne(c => c.ComponentType)
                .WithMany(t => t.Components)
                .HasForeignKey(c => c.ComponentTypesId);
            
            e.HasOne(c => c.ComponentManufacturer)
                .WithMany(m => m.Components)
                .HasForeignKey(c => c.ComponentManufacturersId);
        });

        modelBuilder.Entity<PcComponent>(e =>
        {
            e.HasKey(pc => new { pc.PCId, pc.ComponentCode });
            e.Property(pc => pc.ComponentCode).IsRequired().HasColumnType("char(10)");
            
            e.HasOne(pc => pc.Pc)
                .WithMany(p => p.PcComponents)
                .HasForeignKey(pc => pc.PCId);
            
            e.HasOne(pc => pc.Component)
                .WithMany(c => c.PcComponents)
                .HasForeignKey(pc => pc.ComponentCode);
        });

        modelBuilder.Entity<Pc>().HasData(
             new Pc
             {
                 Id = 1,
                 Name = "Gaming Pc XYZ",
                 Weight = 11.5f,
                 Warranty = 36,
                 CreatedAt = DateTime.Parse("2026-05-08T11:00:00"),
                 Stock = 5
             },
             new Pc
             {
                 Id = 2,
                 Name = "Office Pc Basic",
                 Weight = 7.2f,
                 Warranty = 24,
                 CreatedAt = DateTime.Parse("2026-05-08T12:00:00"),
                 Stock = 12
             },
             new Pc
             {
                 Id = 3,
                 Name = "Workstation Pro",
                 Weight = 13.8f,
                 Warranty = 48,
                 CreatedAt = DateTime.Parse("2026-05-08T13:00:00"),
                 Stock = 3
             }
         );

         modelBuilder.Entity<ComponentType>().HasData(
             new ComponentType
             {
                 Id = 1,
                 Abbreviation = "CPU",
                 Name = "Processor"
             },
             new ComponentType
             {
                 Id = 2,
                 Abbreviation = "GPU",
                 Name = "Graphics Card"
             },
             new ComponentType
             {
                 Id = 3,
                 Abbreviation = "RAM",
                 Name = "Memory"
             }
         );

         modelBuilder.Entity<ComponentManufacturer>().HasData(
             new ComponentManufacturer
             {
                 Id = 1,
                 Abbreviation = "INT",
                 FullName = "Intel Corporation",
                 FoundationDate = DateOnly.Parse("1968-07-18")
             },
             new ComponentManufacturer
             {
                 Id = 2,
                 Abbreviation = "NVD",
                 FullName = "NVIDIA Corporation",
                 FoundationDate = DateOnly.Parse("1993-04-05")
             },
             new ComponentManufacturer
             {
                 Id = 3,
                 Abbreviation = "COR",
                 FullName = "Corsair Gaming, Inc.",
                 FoundationDate = DateOnly.Parse("1994-01-01")
             }
         );

         modelBuilder.Entity<Component>().HasData(
             new Component
             {
                 Code = "CPU001",
                 Name = "Intel Core i5-14600K",
                 Description = "14-core desktop processor",
                 ComponentManufacturersId = 1,
                 ComponentTypesId = 1
             },
             new Component
             {
                 Code = "GPU001",
                 Name = "NVIDIA GeForce RTX 4070",
                 Description = "High performance graphics card",
                 ComponentManufacturersId = 2,
                 ComponentTypesId = 2
             },
             new Component
             {
                 Code = "RAM001",
                 Name = "Corsair Vengeance 32GB",
                 Description = "32GB DDR5 memory kit",
                 ComponentManufacturersId = 3,
                 ComponentTypesId = 3
             }
         );

         modelBuilder.Entity<PcComponent>().HasData(
             new PcComponent
             {
                 PCId = 1,
                 ComponentCode = "CPU001",
                 Amount = 1
             },
             new PcComponent
             {
                 PCId = 1,
                 ComponentCode = "GPU001",
                 Amount = 1
             },
             new PcComponent
             {
                 PCId = 1,
                 ComponentCode = "RAM001",
                 Amount = 2
             }
         );
    }
}