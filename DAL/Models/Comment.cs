using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
	public class Comment
	{
		
		public int ID { get; set; }

		[Required]
		public int PostId { get; set; }

		[Required]
		public int UserId { get; set; }

		public string? Content { get; set; }

		public string? Photo { get; set; }    //?

		public DateTime Created_At { get; set; }// flu api
	  
		public bool Is_Deleted { get; set; } = false;


		// nav prpperties
		[ForeignKey(nameof(UserId))]
		public User User { get; set; }// comment has one user    


        [ForeignKey(nameof(PostId))]
        public Post Post { get; set; }  // comm has one post

		// like/comment nav prop

		public ICollection<Like_Comment> Likes_Comment{ get; set; } = new HashSet<Like_Comment>(); // one comeent has many likes

	}
}
