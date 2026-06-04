using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dtos.Pets
{
    public class Update_Pet_Dto
    {
        public string? Name { get; set; }
        public string? Type { get; set; }
        public int? Age { get; set; }
        public string? Gender { get; set; }
        public string? Photo { get; set; }
    }
}