using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configurations
{
    internal class Post_Save_Configuration : IEntityTypeConfiguration<Post_Save>
    {
        public void Configure(EntityTypeBuilder<Post_Save> builder)
        {
            builder.ToTable("Post_Saves");

            builder.HasKey(ps => new { ps.User_Id, ps.Post_Id });

            builder.Property(ps => ps.Saved_At).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(ps => ps.Is_Deleted).HasDefaultValue(false);

            builder.HasOne(ps => ps.User)
                   .WithMany(u => u.Post_Saves)
                   .HasForeignKey(ps => ps.User_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ps => ps.Post)
                   .WithMany(p => p.Post_Saves)
                   .HasForeignKey(ps => ps.Post_Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(ps => ps.Post_Id);
            builder.HasIndex(ps => ps.Is_Deleted);
        }
    }
}
