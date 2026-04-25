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
    internal class Like_CommentConfiguration : IEntityTypeConfiguration<Like_Comment>
    {
        public void Configure(EntityTypeBuilder<Like_Comment> builder)
        {
            // 1. Handle the timestamp
            builder.Property(b => b.Created_At)
                .HasDefaultValueSql("GETUTCDATE()");

            // 2. Handle the soft delete logic
            builder.HasQueryFilter(c => !c.Is_Deleted);
        }
    }
}
