using InventoryOfThings.Data.Core.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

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
