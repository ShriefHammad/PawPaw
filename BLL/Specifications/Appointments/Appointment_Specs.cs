using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Appointments
{
    public class Appointment_With_Includes_Spec : BaseSpecification<Appointment>
    {
        public Appointment_With_Includes_Spec(string currentUserId, bool isPetOwner = false)
            : base(a => !a.Is_Deleted &&
                        (isPetOwner ? a.Pet_Owner_Id == currentUserId : a.Vet_Id == currentUserId))
        {
            Add_Include(a => a.Pet_Owner);
            Add_Include(a => a.Vet);
            Add_OrderByDesc(a => a.Date);
        }

        public Appointment_With_Includes_Spec(string vetId)
            : base(a => !a.Is_Deleted && a.Vet_Id == vetId)
        {
            Add_Include(a => a.Pet_Owner);
            Add_Include(a => a.Vet);
            Add_OrderByDesc(a => a.Date);
        }

        public Appointment_With_Includes_Spec(int id)
            : base(a => a.Appointment_Id == id && !a.Is_Deleted)
        {
            Add_Include(a => a.Pet_Owner);
            Add_Include(a => a.Vet);
        }
    }
}