using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class StrayPet
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Photo { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }

        [Required, MaxLength(20)]
        public string Status { get; set; } = "Reported"; // Reported, PickedUp

        public string? PickedUp_By { get; set; } // UserId of the founder who picked up
    }
}