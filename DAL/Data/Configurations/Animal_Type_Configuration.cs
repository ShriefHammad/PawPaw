using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Animal_Type_Configuration : IEntityTypeConfiguration<Animal_Type>
    {
        public void Configure(EntityTypeBuilder<Animal_Type> builder)
        {
            builder.ToTable("Animal_Types");

            builder.HasKey(a => a.Animal_Type_Id);

            builder.Property(a => a.Name).IsRequired().HasMaxLength(100);
            builder.Property(a => a.Pic_Url).HasMaxLength(500);
            builder.Property(a => a.Is_Deleted).HasDefaultValue(false);

            builder.HasOne(a => a.Category)
                   .WithMany(c => c.Animal_Types)
                   .HasForeignKey(a => a.Category_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => a.Category_Id);
            builder.HasIndex(a => a.Is_Deleted);
        }
    }
}
