using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Appointment
    {
        
        [Key]
        public int Id { get; set; }

       
        public int Owner_Id { get; set; }
        public int Vet_Id { get; set; }      
        public DateTime Date { get; set; }
        public string Status { get; set; } = "Pending";
        public int Row_Version { get; set; } = 1;
        public bool Is_Deleted { get; set; } = false;
        public DateTime Created_At { get; set; }


        //navs

        [ForeignKey(nameof(Owner_Id))]
        public  Pet_Owner Owner { get; set; } = null!;

        [ForeignKey(nameof(Vet_Id))]
        public  Vet Vet { get; set; } = null!;
    }
}
