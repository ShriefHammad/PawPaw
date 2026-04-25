using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Post
    {
   
        public int ID { get; set; }

        public string? Content { get; set; }
        public DateTime CreatedAt { get; set; } /// api
        public string? Photo { get; set; }
        public string? Video { get; set; }
        public bool IsDeleted { get; set; } = false;

        public int UserId { get; set; }
        public User User { get; set; } // nav prop
        public ICollection<Comment> Comments { get; set; } = new HashSet<Comment>();
        // saved posts - like posts nav prop
    }
}
