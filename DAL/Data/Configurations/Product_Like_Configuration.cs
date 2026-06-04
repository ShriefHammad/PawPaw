using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Product_Like_Configuration : IEntityTypeConfiguration<Product_Like>
    {
        public void Configure(EntityTypeBuilder<Product_Like> builder)
        {
            builder.ToTable("Product_Likes");

            builder.HasKey(pl => new { pl.User_Id, pl.Product_Id });

            builder.Property(pl => pl.Created_At).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(pl => pl.Is_Deleted).HasDefaultValue(false);

            builder.HasOne(pl => pl.User)
                   .WithMany(u => u.Product_Likes)
                   .HasForeignKey(pl => pl.User_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pl => pl.Product)
                   .WithMany(p => p.Product_Likes)
                   .HasForeignKey(pl => pl.Product_Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(pl => pl.Product_Id);
            builder.HasIndex(pl => pl.Is_Deleted);
        }
    }
}
