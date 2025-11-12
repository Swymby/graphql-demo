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
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.OwnsMany(p => p.Prices, price =>
            {
                price.WithOwner().HasForeignKey("ProductId");

                // Composite key: ProductId + Currency
                price.HasKey("ProductId", nameof(ProductPrice.Currency));

                price.Property(p => p.Currency).HasConversion<string>();
            });
        }
    }
}
