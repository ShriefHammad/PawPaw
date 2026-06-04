using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class Vet_Availability
    {
        [Key]
        public int Avail_Id { get; set; }

        [Required]
        public string Vet_Id { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Day_Of_Week { get; set; } = string.Empty;

        [Required]
        public TimeSpan Start_Time { get; set; }

        [Required]
        public TimeSpan End_Time { get; set; }

        public bool Is_Deleted { get; set; } = false;

        [ForeignKey(nameof(Vet_Id))]
        public Vet? Vet { get; set; }
    }
}
