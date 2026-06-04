using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Post_Like_Configuration : IEntityTypeConfiguration<Post_Like>
    {
        public void Configure(EntityTypeBuilder<Post_Like> builder)
        {
            builder.ToTable("Post_Likes");

            builder.HasKey(pl => new { pl.User_Id, pl.Post_Id });

            builder.Property(pl => pl.Created_At).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(pl => pl.Is_Deleted).HasDefaultValue(false);

            builder.HasOne(pl => pl.User)
                   .WithMany(u => u.Post_Likes)
                   .HasForeignKey(pl => pl.User_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pl => pl.Post)
                   .WithMany(p => p.Post_Likes)
                   .HasForeignKey(pl => pl.Post_Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(pl => pl.Post_Id);
            builder.HasIndex(pl => pl.Is_Deleted);
        }
    }
}
