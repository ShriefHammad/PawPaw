using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Category
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Pic_Url { get; set; }
        public bool Is_Deleted { get; set; } = false;


        // nav property 1
        public ICollection<Animal_Type> Animal_Types {  get; set; } = new HashSet<Animal_Type>(); //one category with many animal types


    }
}
