using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class ChatSession
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int UserId { get; set; }  

        [Required]
        public DateTime Started_At { get; set; }// fluent aipi for the time 

        public bool Is_Deleted { get; set; } = false;

        /// naav properties 2
        public ICollection<Chat_Message> chat_Messages { get; set; } = new HashSet<Chat_Message>(); // thechat session has many messages
        
        public User user { get; set; } // sessoin has one user
    }

}
