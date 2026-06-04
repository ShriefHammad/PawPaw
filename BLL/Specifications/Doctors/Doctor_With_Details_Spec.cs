using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Doctors
{
    public class Doctor_With_Details_Spec : BaseSpecification<Vet>
    {
        /// <summary>
        /// Used for GET all — with filtering, eager loading, ordering, and pagination.
        /// </summary>
        public Doctor_With_Details_Spec(Doctor_Params doctorParams)
            : base(v =>
                !v.Is_Deleted &&
                (doctorParams.Specialization == null ||
                 v.Specialization.ToLower().Contains(doctorParams.Specialization.ToLower())))
        {
            Add_Include(v => v.Vet_Availabilities);
            Add_Include(v => v.Vet_Ratings_Received);
            Add_OrderBy(v => v.Full_Name);
            Apply_Pagination(
                (doctorParams.Page_Index - 1) * doctorParams.Page_Size,
                doctorParams.Page_Size);
        }

        /// <summary>
        /// Used for GET by id — single doctor with all related data.
        /// </summary>
        public Doctor_With_Details_Spec(string id)
            : base(v => v.Id == id && !v.Is_Deleted)
        {
            Add_Include(v => v.Vet_Availabilities);
            Add_Include(v => v.Vet_Ratings_Received);
        }
    }
}
