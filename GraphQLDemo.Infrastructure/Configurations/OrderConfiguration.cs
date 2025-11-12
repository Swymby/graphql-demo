using GraphQLDemo.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphQLDemo.Infrastructure.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.OwnsMany(o => o.OrderItems, item =>
            {
                // item.ToTable("OrderItems");
                item.WithOwner().HasForeignKey(o => o.OrderId);

                item.OwnsOne(i => i.UnitPrice, price =>
                {
                    price.Property(p => p.Currency).HasConversion<string>();
                });
            });
        }
    }
}
