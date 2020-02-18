using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Persistence.EntityConfig;
using Microsoft.AspNetCore.Identity;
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
            base.OnModelCreating(modelBuilder);

            //const string ADMIN_ID = "a18be9c0-aa65-4af8-bd17-00bd9344e575";l
            //// any guid, but nothing is against to use the same one
            //const string ROLE_ID = ADMIN_ID;
            //modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole
            //{
            //    Id = ROLE_ID,
            //    Name = "admin",
            //    NormalizedName = "admin"
            //});

            //var hasher = new PasswordHasher<IdentityUser>();
            //modelBuilder.Entity<IdentityUser>().HasData(new IdentityUser
            //{
            //    Id = ADMIN_ID,
            //    UserName = "admin",
            //    NormalizedUserName = "admin",
            //    Email = "some-admin-email@nonce.fake",
            //    NormalizedEmail = "some-admin-email@nonce.fake",
            //    EmailConfirmed = true,
            //    PasswordHash = hasher.HashPassword(null, "SOME_ADMIN_PLAIN_PASSWORD1!"),
            //    SecurityStamp = string.Empty
            //});

            //modelBuilder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
            //{
            //    RoleId = ROLE_ID,
            //    UserId = ADMIN_ID
            //});

            modelBuilder.ApplyConfiguration(new ProductConfiguration());
            modelBuilder.ApplyConfiguration(new ContainerConfiguration());
            modelBuilder.ApplyConfiguration(new ContainerProductConfiguration());
            modelBuilder.ApplyConfiguration(new TransactionConfiguration());


            //IdentityUser appUser = new IdentityUser
            //{
            //    Id = Guid.NewGuid().ToString(),
            //    UserName = "tester@test.com",
            //    Email = "tester@test.com",
            //    //NormalizedEmail = "tester@test.com".ToUpper(),
            //    NormalizedUserName = "tester@test.com",
            //    //TwoFactorEnabled = false,
            //    //EmailConfirmed = true,
            //    //PhoneNumber = "123456789",
            //    //PhoneNumberConfirmed = false
            //};

            //IPasswordHasher<IdentityUser> ph = new PasswordHasher<IdentityUser>();
            //appUser.SecurityStamp = Guid.NewGuid().ToString();
            //appUser.PasswordHash = ph.HashPassword(appUser, "Test123!");

            //modelBuilder.Entity<IdentityRole>().HasData(
            //    new IdentityRole { Name = "Admin", NormalizedName = "ADMIN" },
            //    new IdentityRole { Name = "User", NormalizedName = "USER" }
            //);
            //modelBuilder.Entity<IdentityUser>().HasData(
            //    appUser
            //);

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


        }
        #endregion
    }
}
