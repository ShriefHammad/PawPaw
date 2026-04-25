using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Like_Post
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PostId { get; set; }
        public DateTime Created_At { get; set; } 
        public bool Is_Deleted { get; set; } = false;

        /////// navs
        [ForeignKey(nameof(PostId))]
        public Post? post { get; set; }

        [ForeignKey(nameof(UserId))]
        public User? user { get; set; }

    }
}
