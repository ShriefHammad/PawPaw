using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Marketplace
{
    public class Product_Count_Spec : BaseSpecification<Product>
    {
        /// <summary>Same filters as Product_Spec but no includes/sort/pagination — used for total count.</summary>
        public Product_Count_Spec(Product_Params @params)
            : base(p =>
                !p.Is_Deleted &&
                (@params.Animal_Type_Id == null || p.Animal_Type_Id == @params.Animal_Type_Id) &&
                (@params.Category_Id == null || p.Animal_Type!.Category_Id == @params.Category_Id) &&
                (string.IsNullOrEmpty(@params.Search) || p.Name.ToLower().Contains(@params.Search.ToLower())))
        {
        }
    }
}
