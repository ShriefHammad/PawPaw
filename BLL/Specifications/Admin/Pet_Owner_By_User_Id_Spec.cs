using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Admin
{
    /// <summary>Returns the Pet_Owner record for a given Identity user id (TPT inheritance).</summary>
    public class Pet_Owner_By_User_Id_Spec : BaseSpecification<Pet_Owner>
    {
        public Pet_Owner_By_User_Id_Spec(string user_id)
            : base(p => p.Id == user_id)
        {
        }
    }
}
