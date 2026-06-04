using System.ComponentModel.DataAnnotations;

namespace Core.Dtos.Auth
{
    public class Register_Doctor_Dto
    {
        [Required, MaxLength(100)]
        public string Full_Name { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string User_Name { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6,
            ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; } = string.Empty;

        [Required, Phone, MaxLength(20)]
        public string Phone_Number { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Profile_Photo { get; set; }

        [Required, MaxLength(150)]
        public string Specialization { get; set; } = string.Empty;

        [Required]
        public string CV { get; set; } = string.Empty;

        public List<Vet_Availability_Dto> Working_Hours { get; set; } = new();
    }
}
