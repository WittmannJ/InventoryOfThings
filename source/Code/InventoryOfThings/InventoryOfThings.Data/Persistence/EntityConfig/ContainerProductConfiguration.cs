using InventoryOfThings.Data.Core.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Persistence.EntityConfig
{
    public class ContainerProductConfiguration : IEntityTypeConfiguration<ContainerProduct>
    {
        public void Configure(EntityTypeBuilder<ContainerProduct> builder)
        {
            builder.HasKey(cp => new { cp.ContainerId, cp.ProductId });

        }
    }
}
