using System.ComponentModel.DataAnnotations;

namespace Core.Dtos.Auth
{
    public class Vet_Availability_Dto
    {
        [Required, MaxLength(20)]
        public string Day_Of_Week { get; set; } = string.Empty;

        [Required]
        public TimeSpan Start_Time { get; set; }

        [Required]
        public TimeSpan End_Time { get; set; }
    }
}
