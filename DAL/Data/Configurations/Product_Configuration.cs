using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Product_Configuration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");

            builder.HasKey(p => p.Product_Id);

            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Description).HasMaxLength(1000);
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)");
            builder.Property(p => p.Pic_Url).HasMaxLength(500);
            builder.Property(p => p.Is_Deleted).HasDefaultValue(false);

            builder.HasOne(p => p.Animal_Type)
                   .WithMany(a => a.Products)
                   .HasForeignKey(p => p.Animal_Type_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Seller)
                   .WithMany(u => u.Listed_Products)
                   .HasForeignKey(p => p.Seller_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(p => p.Animal_Type_Id);
            builder.HasIndex(p => p.Seller_Id);
            builder.HasIndex(p => p.Is_Deleted);
        }
    }
}
