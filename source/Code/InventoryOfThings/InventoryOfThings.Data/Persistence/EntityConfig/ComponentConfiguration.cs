using InventoryOfThings.Data.Core.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Persistence.EntityConfig
{
    public class ComponentConfiguration : IEntityTypeConfiguration<Component>
    {
        // TODO: delete if unecessary - test before
        //out of date
        //public ComponentConfiguration(EntityTypeBuilder<Component> entity)
        //{
        //    //Set characteristics for Component attributes
        //    //e.g. entity.Property(c => c.Description).IsRequired().HasMaxLength(40);
        //}

        public void Configure(EntityTypeBuilder<Component> builder)
        {
            //Set characteristics for Component attributes
            //e.g. builder.Property(b => b.Description).IsRequired().HasMaxLength(30);
        }
    }
}
