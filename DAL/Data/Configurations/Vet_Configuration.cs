using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Vet_Configuration : IEntityTypeConfiguration<Vet>
    {
        public void Configure(EntityTypeBuilder<Vet> builder)
        {
            builder.ToTable("Vets");

            builder.Property(v => v.Specialization)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(v => v.CV)
                   .IsRequired();
        }
    }
}
