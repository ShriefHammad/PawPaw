using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class Order
    {
        [Key]
        public int Order_Id { get; set; }

        [Required]
        public string User_Id { get; set; } = string.Empty;

        [Required]
        public int Product_Id { get; set; }

        public int Quantity { get; set; }

        [Required, MaxLength(50)]
        public string Status { get; set; } = "Pending";

        public DateTime Created_At { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(User_Id))]
        public User? User { get; set; }

        [ForeignKey(nameof(Product_Id))]
        public Product? Product { get; set; }
    }
}
