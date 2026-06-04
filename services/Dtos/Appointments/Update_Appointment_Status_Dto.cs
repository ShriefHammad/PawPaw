using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dtos.Appointments
{
    public class Update_Appointment_Status_Dto
    {
        [Required]
        public string Status { get; set; } = string.Empty; // Confirmed, Completed, Cancelled
    }
}
