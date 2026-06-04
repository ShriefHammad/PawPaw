using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Vet_Availability_Configuration : IEntityTypeConfiguration<Vet_Availability>
    {
        public void Configure(EntityTypeBuilder<Vet_Availability> builder)
        {
            builder.ToTable("Vet_Availabilities");

            builder.HasKey(va => va.Avail_Id);

            builder.Property(va => va.Day_Of_Week)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(va => va.Is_Deleted)
                   .HasDefaultValue(false);

            builder.HasOne(va => va.Vet)
                   .WithMany(v => v.Vet_Availabilities)
                   .HasForeignKey(va => va.Vet_Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(va => new { va.Vet_Id, va.Day_Of_Week });
        }
    }
}
