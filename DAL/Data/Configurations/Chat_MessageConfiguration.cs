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
    internal class  : IEntityTypeConfiguration<Chat_Message>
    {
        public void Configure(EntityTypeBuilder<Chat_Message> builder)
        {

            builder.Property(b => b.Sent_At)
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
