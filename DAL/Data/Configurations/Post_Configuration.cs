using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Post_Configuration : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            builder.ToTable("Posts");

            builder.HasKey(p => p.Post_Id);

            builder.Property(p => p.Photo).HasMaxLength(500);
            builder.Property(p => p.Video).HasMaxLength(500);
            builder.Property(p => p.Created_At).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(p => p.Is_Deleted).HasDefaultValue(false);

            builder.HasOne(p => p.User)
                   .WithMany(u => u.Posts)
                   .HasForeignKey(p => p.User_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(p => p.User_Id);
            builder.HasIndex(p => p.Created_At);
            builder.HasIndex(p => p.Is_Deleted);
        }
    }
}
