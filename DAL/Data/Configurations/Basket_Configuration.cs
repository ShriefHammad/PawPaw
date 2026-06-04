using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Basket_Configuration : IEntityTypeConfiguration<Basket>
    {
        public void Configure(EntityTypeBuilder<Basket> builder)
        {
            builder.ToTable("Baskets");

            builder.HasKey(b => new { b.User_Id, b.Product_Id });

            builder.Property(b => b.Added_At).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(b => b.Is_Deleted).HasDefaultValue(false);

            builder.HasOne(b => b.User)
                   .WithMany(u => u.Baskets)
                   .HasForeignKey(b => b.User_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Product)
                   .WithMany(p => p.Baskets)
                   .HasForeignKey(b => b.Product_Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(b => b.User_Id);
            builder.HasIndex(b => b.Is_Deleted);
        }
    }
}
