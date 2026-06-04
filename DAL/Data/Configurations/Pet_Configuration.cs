using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Pet_Configuration : IEntityTypeConfiguration<Pet>
    {
        public void Configure(EntityTypeBuilder<Pet> builder)
        {
            builder.ToTable("Pets");

            builder.HasKey(p => p.Pet_Id);

            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Type).IsRequired().HasMaxLength(50);
            builder.Property(p => p.Gender).HasMaxLength(10);
            builder.Property(p => p.Photo).HasMaxLength(500);
            builder.Property(p => p.Is_Deleted).HasDefaultValue(false);

            builder.HasOne(p => p.Pet_Owner)
                   .WithMany(po => po.Pets)
                   .HasForeignKey(p => p.Pet_Owner_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(p => p.Pet_Owner_Id);
            builder.HasIndex(p => p.Is_Deleted);
        }
    }
}
