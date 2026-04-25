using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Pet_Owner : User
    {
        
        public int User_Id { get; set; }
        // pet nav pprop
        public ICollection<Pet> Pets { get; set; } = new HashSet<Pet>(); // user has many pets
        public User User { get; set; }
        public  ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();

    }
} 

