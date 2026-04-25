using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Product
    {

        public int ID { get; set; } 

        public int Animal_TypeId { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public string? Pic_Url { get; set; }

        public int Quantity { get; set; } = 0; 
        public bool Is_Deleted { get; set; } = false;

        // --- Navigation Property ---

        public Animal_Type Animal_Type { get; set; }
    }
}
