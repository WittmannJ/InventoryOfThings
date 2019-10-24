using InventoryOfThings.Data.Core.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Persistence.EntityConfig
{
    public class ContainerConfiguration : IEntityTypeConfiguration<Container>
    {
        public void Configure(EntityTypeBuilder<Container> builder)
        {
            //Set characteristics for Component attributes
            //e.g. builder.Property(b => b.Description).IsRequired().HasMaxLength(30);

            //builder.HasMany(c => c.Products)
            //    .WithOne().HasForeignKey(c => c.ProductId);

            //builder.HasMany(c => c.Containers)
            //    .WithOne().HasForeignKey(c => c.ParentContainerId);

            //builder.HasMany(c => c.Containers)
            //    .WithOne().HasForeignKey(c => c.ChildContainerId);

            //builder.HasOne(c => c.Parent).WithOne();
        }
    }
}
