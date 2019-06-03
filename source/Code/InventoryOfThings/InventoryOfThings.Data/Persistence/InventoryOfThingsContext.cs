using InventoryOfThings.Data.Core.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Persistence
{
    public class InventoryOfThingsContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //TODO: Set Connection for our DB
        }

        #region Tables
        public DbSet<Component> Components { get; set; }
        #endregion

        #region Configurations
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //TODO: Check how to add Model Configurations with EF-Core
            //TODO: Database.setInitializer<CuveeContext>(null) => Was macht das genau und wie übersetze ich das ins EF-Core
            //TODO: base.OnModelCreating(modelBuilder) => Was macht das genau und wie übersetze ich das in EF-Core
        }
        #endregion
    }
}
