//using InventoryOfThings.Data.Core.Domain;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace InventoryOfThings.Data.Persistence.EntityConfig
//{
//    public class ContainerContainerConfiguration : IEntityTypeConfiguration<ContainerContainer>
//    {
//        public void Configure(EntityTypeBuilder<ContainerContainer> builder)
//        {
//            builder.HasKey(cc => new { cc.ParentContainerId, cc.ChildContainerId});
//        }
//    }
//}
