using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class VetAvailability
    {
        [Key]      
        public int ID { get; set; }

        [Required]
        public int VetId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Day_Of_Week { get; set; }

        [Required]
        [Column("Start_Time")]
        public TimeSpan Start_Time { get; set; } 

        [Required]
        public TimeSpan End_Time { get; set; }

        public bool Is_Deleted { get; set; } = false;

        // --- Navigation Property ---
        [ForeignKey("VetId")]
        public Vet Vet { get; set; }//
    }
}
