using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data.Configurations
{
    internal class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {

            builder.HasIndex(a => new { a.Owner_Id, a.Vet_Id, a.Date })
                   .IsUnique();

            builder.Property(a => a.Row_Version)
                   .IsConcurrencyToken()
                   .HasDefaultValue(1);

            builder.HasOne(a => a.Owner)
                   .WithMany(o => o.Appointments)
                   .HasForeignKey(a => a.Owner_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Vet)
                   .WithMany(v => v.Appointments)
                   .HasForeignKey(a => a.Vet_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(a => !a.Is_Deleted);
        }
    }
    }
}
