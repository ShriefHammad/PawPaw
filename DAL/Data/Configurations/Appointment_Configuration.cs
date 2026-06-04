using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Appointment_Configuration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.ToTable("Appointments");

            builder.HasKey(a => a.Appointment_Id);

            builder.Property(a => a.Status).IsRequired().HasMaxLength(50).HasDefaultValue("Pending");
            builder.Property(a => a.Row_Version).HasDefaultValue(1);
            builder.Property(a => a.Is_Deleted).HasDefaultValue(false);
            builder.Property(a => a.Created_At).HasDefaultValueSql("GETUTCDATE()");

            // Restrict both sides to prevent multiple cascade paths through AspNetUsers
            builder.HasOne(a => a.Pet_Owner)
                   .WithMany(po => po.Appointments)
                   .HasForeignKey(a => a.Pet_Owner_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Vet)
                   .WithMany(v => v.Appointments)
                   .HasForeignKey(a => a.Vet_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => a.Pet_Owner_Id);
            builder.HasIndex(a => a.Vet_Id);
            builder.HasIndex(a => a.Date);
            builder.HasIndex(a => a.Status);
            builder.HasIndex(a => a.Is_Deleted);
        }
    }
}
