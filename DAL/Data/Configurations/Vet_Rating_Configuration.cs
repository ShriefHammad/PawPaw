using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Vet_Rating_Configuration : IEntityTypeConfiguration<Vet_Rating>
    {
        public void Configure(EntityTypeBuilder<Vet_Rating> builder)
        {
            builder.ToTable("Vet_Ratings");

            builder.HasKey(vr => new { vr.Pet_Owner_Id, vr.Vet_Id });

            builder.Property(vr => vr.Rating).IsRequired();
            builder.Property(vr => vr.Comment).HasMaxLength(1000);
            builder.Property(vr => vr.Created_At).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(vr => vr.Is_Deleted).HasDefaultValue(false);

            // Restrict both FKs — same reason as Appointment (multi-cascade-path prevention)
            builder.HasOne(vr => vr.Pet_Owner)
                   .WithMany(po => po.Vet_Ratings_Given)
                   .HasForeignKey(vr => vr.Pet_Owner_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(vr => vr.Vet)
                   .WithMany(v => v.Vet_Ratings_Received)
                   .HasForeignKey(vr => vr.Vet_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(vr => vr.Vet_Id);
            builder.HasIndex(vr => vr.Is_Deleted);
        }
    }
}
