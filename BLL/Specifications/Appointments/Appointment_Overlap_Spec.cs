using Core.Specifications;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Specifications.Appointments
{
    public class Appointment_Overlap_Spec : BaseSpecification<Appointment>
    {
        public Appointment_Overlap_Spec(string vetId, DateTime date)
            : base(a => a.Vet_Id == vetId && a.Date == date && !a.Is_Deleted)
        {
        }
    }
}
