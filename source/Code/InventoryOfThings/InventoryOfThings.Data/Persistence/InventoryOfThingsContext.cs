using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Persistence.EntityConfig;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;

namespace InventoryOfThings.Data.Persistence
{
    public class InventoryOfThingsContext : IdentityDbContext 
    {

        public InventoryOfThingsContext()
        {

        }
        public InventoryOfThingsContext(DbContextOptions<InventoryOfThingsContext> options) : base (options)
        {

        }

        #region Tables
        public DbSet<Product> Products { get; set; }

        public DbSet<Container> Containers { get; set; }

        public DbSet<ContainerProduct> ContainerProducts { get; set; }

        public DbSet<Transaction> Transactions { get; set; }

        #endregion

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionStringBuilder = new SqliteConnectionStringBuilder { DataSource = "database/InventoryOfThingsDbTest.db" };
            var connectionString = connectionStringBuilder.ToString();
            var connection = new SqliteConnection(connectionString);

            optionsBuilder.UseSqlite(connection);
        }

        #region Configurations
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ProductConfiguration());
            modelBuilder.ApplyConfiguration(new ContainerConfiguration());
            modelBuilder.ApplyConfiguration(new ContainerProductConfiguration());
            modelBuilder.ApplyConfiguration(new TransactionConfiguration());

            //Container Schrank1 = new Container()
            //{
            //    Id = Guid.NewGuid(),
            //    Name = "Schrank1",
            //    Description = "bla",
            //    ShortDescription = "blub",
            //    QR = null,
            //    //Products = null,
            //    //Parent = null,
            //    ParentID = null
            //};

            //Container Regalfach1 = new Container()
            //{
            //    Id = Guid.NewGuid(),
            //    Name = "Regalfach1",
            //    Description = "Regalfach1 Kommentar",
            //    ShortDescription = "Kurzer Regalfach1 Kommentar",
            //    QR = null,
            //    //Parent = Schrank1,
            //    Products = null,
            //    ParentID = Schrank1.Id
            //};

            //Container Regalfach2 = new Container()
            //{
            //    Id = Guid.NewGuid(),
            //    Name = "Regalfach2",
            //    Description = "Regalfach2 Kommentar",
            //    ShortDescription = "Kurzer Regalfach2 Kommentar",
            //    QR = null,
            //    //Parent = Schrank1,
            //    Products = null,
            //    ParentID = Schrank1.Id
            //};

            //Container Regalfach3 = new Container()
            //{
            //    Id = Guid.NewGuid(),
            //    Name = "Regalfach3",
            //    Description = "Regalfach3 Kommentar",
            //    ShortDescription = "Kurzer Regalfach3 Kommentar",
            //    QR = null,
            //    //Parent = Schrank1,
            //    Products = null,
            //    ParentID = Schrank1.Id
            //};

            //modelBuilder.Entity<Container>().HasData(Schrank1, Regalfach1, Regalfach2, Regalfach3);

            base.OnModelCreating(modelBuilder);
        }
        #endregion
    }
}
