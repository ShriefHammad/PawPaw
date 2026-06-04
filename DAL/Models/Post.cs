using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class Post
    {
        [Key]
        public int Post_Id { get; set; }

        [Required]
        public string User_Id { get; set; } = string.Empty;

        public string? Content { get; set; }

        [MaxLength(500)]
        public string? Photo { get; set; }

        [MaxLength(500)]
        public string? Video { get; set; }

        public DateTime Created_At { get; set; } = DateTime.UtcNow;

        public bool Is_Deleted { get; set; } = false;

        [ForeignKey(nameof(User_Id))]
        public User? User { get; set; }

        public ICollection<Comment> Comments { get; set; }
            = new HashSet<Comment>();

        public ICollection<Post_Like> Post_Likes { get; set; }
            = new HashSet<Post_Like>();

        public ICollection<Post_Save> Post_Saves { get; set; }
            = new HashSet<Post_Save>();
    }
}
