using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class Pet
    {
        [Key]
        public int Pet_Id { get; set; }

        [Required]
        public string Pet_Owner_Id { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Type { get; set; } = string.Empty;

        public int Age { get; set; }

        [MaxLength(10)]
        public string? Gender { get; set; }

        [MaxLength(500)]
        public string? Photo { get; set; }

        public bool Is_Deleted { get; set; } = false;

        [ForeignKey(nameof(Pet_Owner_Id))]
        public Pet_Owner? Pet_Owner { get; set; }
    }
}
