using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dtos.Appointments
{
    public class Create_Appointment_Dto
    {
        [Required]
        public string Vet_Id { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }
    }
}
