using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    // Composite PK: (User_Id, Product_Id) — configured via Fluent API
    public class Product_Like
    {
        public string User_Id { get; set; } = string.Empty;

        public int Product_Id { get; set; }

        public DateTime Created_At { get; set; } = DateTime.UtcNow;

        public bool Is_Deleted { get; set; } = false;

        [ForeignKey(nameof(User_Id))]
        public User? User { get; set; }

        [ForeignKey(nameof(Product_Id))]
        public Product? Product { get; set; }
    }
}
