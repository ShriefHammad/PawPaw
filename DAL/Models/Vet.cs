using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class Vet : User
    {
        [Required, MaxLength(150)]
        public string Specialization { get; set; } = string.Empty;

        [Required]
        public string CV { get; set; } = string.Empty;

        public ICollection<Vet_Availability> Vet_Availabilities { get; set; }
            = new HashSet<Vet_Availability>();

        public ICollection<Appointment> Appointments { get; set; }
            = new HashSet<Appointment>();

        public ICollection<Vet_Rating> Vet_Ratings_Received { get; set; }
            = new HashSet<Vet_Rating>();
    }
}
