using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Pet_Owner_Configuration : IEntityTypeConfiguration<Pet_Owner>
    {
        public void Configure(EntityTypeBuilder<Pet_Owner> builder)
        {
            builder.ToTable("Pet_Owners");
        }
    }
}
