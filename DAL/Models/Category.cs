using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class Category
    {
        [Key]
        public int Category_Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(500)]
        public string? Pic_Url { get; set; }

        public bool Is_Deleted { get; set; } = false;

        public ICollection<Animal_Type> Animal_Types { get; set; }
            = new HashSet<Animal_Type>();
    }
}
