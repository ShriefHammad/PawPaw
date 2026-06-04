using Core.Dtos.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dtos.Appointments
{
    public class Appointment_Response_Dto
    {
        public int Appointment_Id { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime Created_At { get; set; }
        public User_Summary_Dto Pet_Owner { get; set; } = new();
        public User_Summary_Dto Vet { get; set; } = new();
    }
}
