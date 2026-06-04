using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Comment_Configuration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.ToTable("Comments");

            builder.HasKey(c => c.Comment_Id);

            builder.Property(c => c.Photo).HasMaxLength(500);
            builder.Property(c => c.Created_At).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(c => c.Is_Deleted).HasDefaultValue(false);

            builder.HasOne(c => c.User)
                   .WithMany(u => u.Comments)
                   .HasForeignKey(c => c.User_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Post)
                   .WithMany(p => p.Comments)
                   .HasForeignKey(c => c.Post_Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(c => c.Post_Id);
            builder.HasIndex(c => c.User_Id);
            builder.HasIndex(c => c.Is_Deleted);
        }
    }
}
