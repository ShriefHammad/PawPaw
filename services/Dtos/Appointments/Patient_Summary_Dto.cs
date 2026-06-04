using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Core.Dtos.Appointments
{
    public class Patient_Summary_Dto
    {
        public string Id { get; set; } = string.Empty;
        public string Full_Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone_Number { get; set; }
        public string? Profile_Photo { get; set; }
        public int Total_Appointments { get; set; }
    }
}