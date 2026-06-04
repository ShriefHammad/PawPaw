using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class Product
    {
        [Key]
        public int Product_Id { get; set; }

        [Required]
        public int Animal_Type_Id { get; set; }

        [Required]
        public string Seller_Id { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [MaxLength(500)]
        public string? Pic_Url { get; set; }

        public bool Is_Deleted { get; set; } = false;

        [ForeignKey(nameof(Animal_Type_Id))]
        public Animal_Type? Animal_Type { get; set; }

        [ForeignKey(nameof(Seller_Id))]
        public User? Seller { get; set; }

        public ICollection<Product_Like> Product_Likes { get; set; }
            = new HashSet<Product_Like>();

        public ICollection<Product_Save> Product_Saves { get; set; }
            = new HashSet<Product_Save>();

        public ICollection<Basket> Baskets { get; set; }
            = new HashSet<Basket>();

        public ICollection<Order> Orders { get; set; }
            = new HashSet<Order>();
    }
}
