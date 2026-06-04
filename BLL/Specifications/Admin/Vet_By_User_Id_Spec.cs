using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Admin
{
    /// <summary>Returns the Vet record for a given Identity user id (TPT inheritance).
    /// Includes soft-deleted vets so admin can manage them.</summary>
    public class Vet_By_User_Id_Spec : BaseSpecification<Vet>
    {
        public Vet_By_User_Id_Spec(string user_id)
            : base(v => v.Id == user_id)
        {
            Add_Include(v => v.Vet_Availabilities);
        }
    }
}
