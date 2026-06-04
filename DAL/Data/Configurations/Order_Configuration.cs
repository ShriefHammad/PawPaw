using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Order_Configuration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");

            builder.HasKey(o => o.Order_Id);

            builder.Property(o => o.Status).IsRequired().HasMaxLength(50).HasDefaultValue("Pending");
            builder.Property(o => o.Created_At).HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(o => o.User)
                   .WithMany(u => u.Orders)
                   .HasForeignKey(o => o.User_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Product)
                   .WithMany(p => p.Orders)
                   .HasForeignKey(o => o.Product_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(o => o.User_Id);
            builder.HasIndex(o => o.Product_Id);
            builder.HasIndex(o => o.Status);
            builder.HasIndex(o => o.Created_At);
        }
    }
}
