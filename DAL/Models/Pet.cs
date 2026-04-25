using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Pet
    {
        [Key]
        public int Id { get; set; }
        public int Pet_OwnerId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Type { get; set; } 
        public int Age { get; set; } 
        public string Gender { get; set; } 
        public string? Photo { get; set; } 
        public bool Is_Deleted { get; set; } = false;

        // --- Navigation Property ---
        [ForeignKey(nameof(Pet_OwnerId))]      
        public  Pet_Owner Pet_Owner { get; set; } /// nav propery
    }
}
