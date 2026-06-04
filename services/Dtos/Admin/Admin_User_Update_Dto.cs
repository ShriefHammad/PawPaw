using System.ComponentModel.DataAnnotations;

namespace Core.Dtos.Admin
{
    /// <summary>Fields the admin can edit on any user. All optional — null = keep existing.</summary>
    public class Admin_User_Update_Dto
    {
        [MaxLength(200)]
        public string? Full_Name { get; set; }

        [EmailAddress, MaxLength(256)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? Phone_Number { get; set; }

        [MaxLength(500)]
        public string? Profile_Photo { get; set; }

        // Vet-specific (ignored if user is not a Vet)
        [MaxLength(100)]
        public string? Specialization { get; set; }

        [MaxLength(2000)]
        public string? CV { get; set; }
    }
}
