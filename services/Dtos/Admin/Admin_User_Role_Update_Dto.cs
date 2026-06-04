using System.ComponentModel.DataAnnotations;

namespace Core.Dtos.Admin
{
    public class Admin_User_Role_Update_Dto
    {
        [Required]
        public string Role { get; set; } = string.Empty;
    }
}
