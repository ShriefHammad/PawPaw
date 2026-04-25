using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Vet : User
    {
        // user id as a fk 
        [Required]
        public string specialization {  get; set; }

        [Required]
        public string CV { get; set; }
        public  ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    }
}
