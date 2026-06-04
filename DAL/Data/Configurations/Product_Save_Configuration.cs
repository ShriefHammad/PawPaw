using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Product_Save_Configuration : IEntityTypeConfiguration<Product_Save>
    {
        public void Configure(EntityTypeBuilder<Product_Save> builder)
        {
            builder.ToTable("Product_Saves");

            builder.HasKey(ps => new { ps.User_Id, ps.Product_Id });

            builder.Property(ps => ps.Saved_At).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(ps => ps.Is_Deleted).HasDefaultValue(false);

            builder.HasOne(ps => ps.User)
                   .WithMany(u => u.Product_Saves)
                   .HasForeignKey(ps => ps.User_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ps => ps.Product)
                   .WithMany(p => p.Product_Saves)
                   .HasForeignKey(ps => ps.Product_Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(ps => ps.Product_Id);
            builder.HasIndex(ps => ps.Is_Deleted);
        }
    }
}
