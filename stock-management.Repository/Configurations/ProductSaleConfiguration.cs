using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using stock_management.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stock_management.Repository.Configurations
{
    public class ProductSaleConfiguration : IEntityTypeConfiguration<ProductSale>
    {
        public void Configure(EntityTypeBuilder<ProductSale> builder)
        {
            builder.ToTable("Product_Sales");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.ProductId).IsRequired();
            builder.Property(p => p.Amount).IsRequired();
            builder.Property(p => p.Created_at).IsRequired();

            builder.HasOne(p => p.Product).WithMany(p => p.Sales).HasForeignKey(p => p.ProductId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
