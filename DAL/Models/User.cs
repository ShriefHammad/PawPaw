using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class User : IdentityUser
    {
        [Required, MaxLength(100)]
        public string Full_Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Profile_Photo { get; set; }

        public bool Is_Deleted { get; set; } = false;

        // Social
        public ICollection<Post> Posts { get; set; } = new HashSet<Post>();
        public ICollection<Comment> Comments { get; set; } = new HashSet<Comment>();
        public ICollection<Post_Like> Post_Likes { get; set; } = new HashSet<Post_Like>();
        public ICollection<Comment_Like> Comment_Likes { get; set; } = new HashSet<Comment_Like>();
        public ICollection<Product_Like> Product_Likes { get; set; } = new HashSet<Product_Like>();
        public ICollection<Post_Save> Post_Saves { get; set; } = new HashSet<Post_Save>();

        // Marketplace
        public ICollection<Product> Listed_Products { get; set; } = new HashSet<Product>();
        public ICollection<Product_Save> Product_Saves { get; set; } = new HashSet<Product_Save>();
        public ICollection<Basket> Baskets { get; set; } = new HashSet<Basket>();
        public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}
