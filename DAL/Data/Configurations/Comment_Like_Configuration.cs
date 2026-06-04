using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Comment_Like_Configuration : IEntityTypeConfiguration<Comment_Like>
    {
        public void Configure(EntityTypeBuilder<Comment_Like> builder)
        {
            builder.ToTable("Comment_Likes");

            builder.HasKey(cl => new { cl.User_Id, cl.Comment_Id });

            builder.Property(cl => cl.Created_At).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(cl => cl.Is_Deleted).HasDefaultValue(false);

            builder.HasOne(cl => cl.User)
                   .WithMany(u => u.Comment_Likes)
                   .HasForeignKey(cl => cl.User_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cl => cl.Comment)
                   .WithMany(c => c.Comment_Likes)
                   .HasForeignKey(cl => cl.Comment_Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(cl => cl.Comment_Id);
            builder.HasIndex(cl => cl.Is_Deleted);
        }
    }
}
