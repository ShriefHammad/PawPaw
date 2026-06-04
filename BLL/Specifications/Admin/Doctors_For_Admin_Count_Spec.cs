using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Admin
{
    public class Doctors_For_Admin_Count_Spec : BaseSpecification<Vet>
    {
        public Doctors_For_Admin_Count_Spec(Admin_Doctor_Params @params)
            : base(v =>
                (@params.Include_Deleted || !v.Is_Deleted) &&
                (@params.Specialization == null ||
                 v.Specialization.ToLower().Contains(@params.Specialization.ToLower())))
        {
        }
    }
}
