using System.ComponentModel.DataAnnotations;

namespace Core.Dtos.Admin
{
    public class Admin_Order_Status_Update_Dto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
