using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data.Configurations
{
    internal class Pet_OwnerConfiguration : IEntityTypeConfiguration<Pet_Owner>
    {
        public void Configure(EntityTypeBuilder<Pet_Owner> builder)
        {
            // Fluent APIs for this class and then i'll call all the configuration in the
            // DbContext in one line of code for a cleaner aproach  

            // API's :






        }
    }
}
