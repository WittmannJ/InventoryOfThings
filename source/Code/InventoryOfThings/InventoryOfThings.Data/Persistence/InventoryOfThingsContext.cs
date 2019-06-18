using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Persistence.EntityConfig;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Persistence
{
    public class InventoryOfThingsContext : DbContext 
    {
        #region Tables
        public DbSet<Component> Components { get; set; }
        public DbSet<Product> Products { get; set; }

        // First approach for the inherited classes
        //public DbSet<Container> Containers { get; set; }
        //public DbSet<Product> Products { get; set; }
        #endregion

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionStringBuilder = new SqliteConnectionStringBuilder { DataSource = "TEST.db" };
            var connectionString = connectionStringBuilder.ToString();
            var connection = new SqliteConnection(connectionString);

            optionsBuilder.UseSqlite(connection);
        }

        #region Configurations
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ComponentConfiguration());

            // Second approach to add the inherited classes
            //modelBuilder.Entity<Component>()
            //   //.HasOne(c => c.Parent)
            //   //.WithOne()
            //   /* .IsRequired(false)*/;

            modelBuilder.Entity<Component>();

            //modelBuilder.Entity<Container>()
                //.HasMany(c => c.Children)
                //.WithOne()
                /*.IsRequired(false)*/;


            // Fill the database
            modelBuilder.Entity<Product>().HasData(
                new Product()
                {
                    Id = Guid.NewGuid(),
                    Amount = 1,
                    Description = "long description",
                    IsAvailable = true,
                    IsWorking = true,
                    Name = "RaspberryPi",
                    Parent = null,
                    ShortDescription = "short description",
                    QR = "1234"
                },
                new Product()
                {
                    Id = Guid.NewGuid(),
                    Amount = 1,
                    Description = "long description2",
                    IsAvailable = false,
                    IsWorking = false,
                    Name = "RaspberryPi2",
                    Parent = null,
                    ShortDescription = "short description2",
                    QR = "92362390432023"
                }
            );
            base.OnModelCreating(modelBuilder);
        }
        #endregion
    }
}
