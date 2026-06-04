using Core.Dtos.Auth;
using System.ComponentModel.DataAnnotations;

namespace Core.Dtos.Doctors
{
    public class Doctor_Create_Dto
    {
        [Required, MaxLength(100)]
        public string Full_Name { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string User_Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Phone]
        public string? Phone_Number { get; set; }

        [MaxLength(500)]
        public string? Profile_Photo { get; set; }

        [Required, MaxLength(150)]
        public string Specialization { get; set; } = string.Empty;

        [Required]
        public string CV { get; set; } = string.Empty;

        public List<Vet_Availability_Dto> Working_Hours { get; set; } = new();
    }
}
