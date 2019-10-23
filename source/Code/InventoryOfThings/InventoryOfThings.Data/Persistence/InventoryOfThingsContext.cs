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
        //public DbSet<Component> Components { get; set; }
        public DbSet<Product> Products { get; set; }

        public DbSet<Container> Containers { get; set; }

        public DbSet<ContainerProduct> ContainerProducts { get; set; }

        //public DbSet<ContainerContainer> ContainerContainers { get; set; }
        #endregion

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionStringBuilder = new SqliteConnectionStringBuilder { DataSource = "InventoryOfThingsDbTest.db" };
            var connectionString = connectionStringBuilder.ToString();
            var connection = new SqliteConnection(connectionString);

            optionsBuilder.UseSqlite(connection);
        }

        #region Configurations
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration(new ComponentConfiguration());
            modelBuilder.ApplyConfiguration(new ProductConfiguration());
            modelBuilder.ApplyConfiguration(new ContainerConfiguration());
            //modelBuilder.ApplyConfiguration(new ContainerContainerConfiguration());
            modelBuilder.ApplyConfiguration(new ContainerProductConfiguration());



            //modelBuilder.Entity<Component>();

            // Fill the database
            //modelBuilder.Entity<Product>().HasData(
            //    new Product()
            //    {
            //        Id = Guid.NewGuid(),
            //        Amount = 1,
            //        Description = "long description",

            //        IsAvailable = true,
            //        IsWorking = true,
            //        Name = "RaspberryPi",
            //        Parent = null,
            //        ShortDescription = "short description",
            //        QR = "1234"
            //    },
            //    new Product()
            //    {
            //        Id = Guid.NewGuid(),
            //        Amount = 1,
            //        Description = "long description2",
            //        IsAvailable = false,
            //        IsWorking = false,
            //        Name = "RaspberryPi2",
            //        Parent = null,
            //        ShortDescription = "short description2",
            //        QR = "92362390432023"
            //    }
            //);

            /*1 Schrank
             3 Regale
             4 Produkte
             Produkte sind jeweil den 3 Regalen zugeordnet
             ParentId von Product wurde nicht gesetzt, sondern nur der Parten
             */

            //TODO: Klären, ob ich die ProductListe abfragen kann
            //TODO: Komm ich vom Product auf die Location?
            //Product a = new Product()
            //{
            //    Id = Guid.NewGuid(),
            //    Name = "RaspberryPi",
            //};

            //Product b = new Product()
            //{
            //    Id = Guid.NewGuid(),
            //    Name = "ArduinoKit",
            //};

            //Product c = new Product()
            //{
            //    Id = Guid.NewGuid(),
            //    Name = "AmazonDashButton",
            //};

            //Product d = new Product()
            //{
            //    Id = Guid.NewGuid(),
            //    Name = "Scanner",
            //};

            Container Schrank1 = new Container()
            {
                Id = Guid.NewGuid(),
                Name = "Schrank1",
                Description = "bla",
                ShortDescription = "blub",
                QR = null,
                //Products = null,
                //Parent = null,
                ParentID = null
            };

            Container Regalfach1 = new Container()
            {
                Id = Guid.NewGuid(),
                Name = "Regalfach1",
                Description = "Regalfach1 Kommentar",
                ShortDescription = "Kurzer Regalfach1 Kommentar",
                QR = null,
                //Parent = Schrank1,
                Products = null,
                ParentID = Schrank1.Id
            };

            Container Regalfach2 = new Container()
            {
                Id = Guid.NewGuid(),
                Name = "Regalfach2",
                Description = "Regalfach2 Kommentar",
                ShortDescription = "Kurzer Regalfach2 Kommentar",
                QR = null,
                //Parent = Schrank1,
                Products = null,
                ParentID = Schrank1.Id
            };

            Container Regalfach3 = new Container()
            {
                Id = Guid.NewGuid(),
                Name = "Regalfach3",
                Description = "Regalfach3 Kommentar",
                ShortDescription = "Kurzer Regalfach3 Kommentar",
                QR = null,
                //Parent = Schrank1,
                Products = null,
                ParentID = Schrank1.Id
            };
            //schrank1Regal1.Products.Add(a);
            //a.Container = schrank1Regal1;

            //schrank1Regal1.Products.Add(b);
            //b.Container = schrank1Regal1;

            //schrank1Regal2.Products.Add(c);
            //c.Container = schrank1Regal2;

            //schrank1Regal3.Products.Add(d);
            //d.Container = schrank1Regal3;

            modelBuilder.Entity<Container>().HasData(Schrank1, Regalfach1, Regalfach2, Regalfach3);

            base.OnModelCreating(modelBuilder);
        }
        #endregion
    }
}
