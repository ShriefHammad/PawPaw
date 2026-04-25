using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Chat_Message
    {
        [Key]
        public int ID { get; set; } 

        [Required]
        public int SessionId { get; set; }

        [Required]
        public int SenderId { get; set; } //user

        [Required]
        public string Content { get; set; } 

        [Required]
        public DateTime Sent_At { get; set; }// fleunt api==>

        //navigation property
        [ForeignKey(nameof(SessionId))]
        public ChatSession ChatSession { get; set; }// message has one session

        [ForeignKey(nameof(SenderId))]
        public User Sender { get; set; }
    }
}
