using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Admin
{
    public class Doctors_For_Admin_Spec : BaseSpecification<Vet>
    {
        public Doctors_For_Admin_Spec(Admin_Doctor_Params @params)
            : base(v =>
                (@params.Include_Deleted || !v.Is_Deleted) &&
                (@params.Specialization == null ||
                 v.Specialization.ToLower().Contains(@params.Specialization.ToLower())))
        {
            Add_Include(v => v.Vet_Availabilities);
            Add_Include(v => v.Vet_Ratings_Received);
            Add_OrderBy(v => v.Full_Name);
            Apply_Pagination(
                (@params.Page_Index - 1) * @params.Page_Size,
                @params.Page_Size);
        }
    }
}
