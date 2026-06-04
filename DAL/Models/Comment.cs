using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class Comment
    {
        [Key]
        public int Comment_Id { get; set; }

        [Required]
        public string User_Id { get; set; } = string.Empty;

        [Required]
        public int Post_Id { get; set; }

        public string? Content { get; set; }

        [MaxLength(500)]
        public string? Photo { get; set; }

        public DateTime Created_At { get; set; } = DateTime.UtcNow;

        public bool Is_Deleted { get; set; } = false;

        [ForeignKey(nameof(User_Id))]
        public User? User { get; set; }

        [ForeignKey(nameof(Post_Id))]
        public Post? Post { get; set; }

        public ICollection<Comment_Like> Comment_Likes { get; set; }
            = new HashSet<Comment_Like>();
    }
}
