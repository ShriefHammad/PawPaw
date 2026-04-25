using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Animal_Type
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public string Name { get; set; }

        public string? PicUrl { get; set; }

        public bool IsDeleted { get; set; } = false;

        /// Navigation Property => one animal type has one category
        public  Category Category { get; set; } 

        /// /  nav property one animal type has many products

        public ICollection<Product> Products { get; set; } = new HashSet<Product>();

    }
}       
