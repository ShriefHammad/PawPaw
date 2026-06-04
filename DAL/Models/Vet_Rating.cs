using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    // Composite PK: (Pet_Owner_Id, Vet_Id) — configured via Fluent API
    // One pet owner can rate a vet only once
    public class Vet_Rating
    {
        public string Pet_Owner_Id { get; set; } = string.Empty;

        public string Vet_Id { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }

        public DateTime Created_At { get; set; } = DateTime.UtcNow;

        public bool Is_Deleted { get; set; } = false;

        [ForeignKey(nameof(Pet_Owner_Id))]
        public Pet_Owner? Pet_Owner { get; set; }

        [ForeignKey(nameof(Vet_Id))]
        public Vet? Vet { get; set; }
    }
}
