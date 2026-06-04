using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class Animal_Type
    {
        [Key]
        public int Animal_Type_Id { get; set; }

        [Required]
        public int Category_Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Pic_Url { get; set; }

        public bool Is_Deleted { get; set; } = false;

        [ForeignKey(nameof(Category_Id))]
        public Category? Category { get; set; }

        public ICollection<Product> Products { get; set; }
            = new HashSet<Product>();
    }
}
