using InventoryOfThings.Data.Core.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Persistence.EntityConfig
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            //Set characteristics for Component attributes
            //e.g. builder.Property(b => b.Description).IsRequired().HasMaxLength(30);
            //builder.Property(p => p.Name)
            //    .HasMaxLength(30);

            //builder.Property(p => p.Picture)
            //    .IsRequired(false);

            //builder.HasOne(p => p.Container)
            //    .WithMany(c => c.Products)
            //    .HasForeignKey();
        }
    }
}
