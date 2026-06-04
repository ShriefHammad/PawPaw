using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dtos.Pets
{
    public class Pet_Response_Dto
    {
        public int Pet_Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int Age { get; set; }
        public string? Gender { get; set; }
        public string? Photo { get; set; }
    }
}