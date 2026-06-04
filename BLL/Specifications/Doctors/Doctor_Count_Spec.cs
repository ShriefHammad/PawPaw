using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Doctors
{
    /// <summary>
    /// Applies the same filter criteria as Doctor_With_Details_Spec but without
    /// includes or pagination — used exclusively for counting total results.
    /// </summary>
    public class Doctor_Count_Spec : BaseSpecification<Vet>
    {
        public Doctor_Count_Spec(Doctor_Params doctorParams)
            : base(v =>
                !v.Is_Deleted &&
                (doctorParams.Specialization == null ||
                 v.Specialization.ToLower().Contains(doctorParams.Specialization.ToLower())))
        {
        }
    }
}
