using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class User_Configuration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.Full_Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(u => u.Profile_Photo)
                   .HasMaxLength(500);

            builder.Property(u => u.Is_Deleted)
                   .HasDefaultValue(false);

            builder.HasIndex(u => u.Is_Deleted);
        }
    }
}
