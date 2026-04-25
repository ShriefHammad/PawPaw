using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class User : IdentityUser
    {

        [MaxLength(100)]
        public string? Prof_Photo {  get; set; }


        public bool IsDeleted { get; set; } = false;//def 0

        /// nav props
        /// 
        public ICollection<Comment> Comments { get; set; } = new HashSet<Comment>();


    }
}
