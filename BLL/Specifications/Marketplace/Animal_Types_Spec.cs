using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Marketplace
{
    public class Animal_Types_Spec : BaseSpecification<Animal_Type>
    {
        /// <summary>List animal types, optionally filtered by Category_Id, with Category eager-loaded.</summary>
        public Animal_Types_Spec(Animal_Type_Params @params)
            : base(a =>
                !a.Is_Deleted &&
                (@params.Category_Id == null || a.Category_Id == @params.Category_Id))
        {
            Add_Include(a => a.Category!);
            Add_OrderBy(a => a.Name);
        }

        /// <summary>Get single animal type with Category eager-loaded.</summary>
        public Animal_Types_Spec(int id)
            : base(a => a.Animal_Type_Id == id && !a.Is_Deleted)
        {
            Add_Include(a => a.Category!);
        }
    }
}
