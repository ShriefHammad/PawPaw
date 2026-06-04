using Core.Dtos.Auth;
using System.ComponentModel.DataAnnotations;

namespace Core.Dtos.Doctors
{
    public class Doctor_Update_Dto
    {
        [MaxLength(100)]
        public string? Full_Name { get; set; }

        [Phone]
        public string? Phone_Number { get; set; }

        [MaxLength(500)]
        public string? Profile_Photo { get; set; }

        [MaxLength(150)]
        public string? Specialization { get; set; }

        public string? CV { get; set; }

        public List<Vet_Availability_Dto>? Working_Hours { get; set; }
    }
}
