using Core.Specifications;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Specifications.Appointments
{
    public class Vet_Availability_Spec : BaseSpecification<Vet_Availability>
    {
        public Vet_Availability_Spec(string vetId, string dayOfWeek)
            : base(av => av.Vet_Id == vetId && av.Day_Of_Week == dayOfWeek && !av.Is_Deleted)
        {
        }
    }
}
