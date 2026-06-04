using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Admin
{
    public class Products_For_Admin_Count_Spec : BaseSpecification<Product>
    {
        public Products_For_Admin_Count_Spec(Admin_Product_Params @params)
            : base(p =>
                (@params.Include_Deleted || !p.Is_Deleted) &&
                (@params.Animal_Type_Id == null || p.Animal_Type_Id == @params.Animal_Type_Id) &&
                (@params.Category_Id == null || p.Animal_Type!.Category_Id == @params.Category_Id) &&
                (@params.Seller_Id == null || p.Seller_Id == @params.Seller_Id) &&
                (string.IsNullOrEmpty(@params.Search) || p.Name.ToLower().Contains(@params.Search.ToLower())))
        {
        }
    }
}
