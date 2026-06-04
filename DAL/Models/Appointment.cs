using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class Appointment
    {
        [Key]
        public int Appointment_Id { get; set; }

        [Required]
        public string Pet_Owner_Id { get; set; } = string.Empty;

        [Required]
        public string Vet_Id { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        [Required, MaxLength(50)]
        public string Status { get; set; } = "Pending";

        public int Row_Version { get; set; } = 1;

        public bool Is_Deleted { get; set; } = false;

        public DateTime Created_At { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(Pet_Owner_Id))]
        public Pet_Owner? Pet_Owner { get; set; }

        [ForeignKey(nameof(Vet_Id))]
        public Vet? Vet { get; set; }
    }
}
