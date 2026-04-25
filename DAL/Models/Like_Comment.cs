using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Like_Comment
    {

        public int Id { get; set; }
        public int? UserId { get; set; }

        public int? CommentId { get; set; }

        public DateTime Created_At { get; set; }// fluent api
        public bool Is_Deleted { get; set; } = false;

        /// navigation properties
        public User? user { get; set; } // nav prop one 
        public Comment? comment { get; set; }

    }
}
