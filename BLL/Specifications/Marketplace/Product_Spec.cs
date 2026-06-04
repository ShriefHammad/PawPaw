using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Marketplace
{
    public class Product_Spec : BaseSpecification<Product>
    {
        /// <summary>Listing: paginated/filtered/sorted with Animal_Type + Category + Seller eager-loaded.</summary>
        public Product_Spec(Product_Params @params)
            : base(p =>
                !p.Is_Deleted &&
                (@params.Animal_Type_Id == null || p.Animal_Type_Id == @params.Animal_Type_Id) &&
                (@params.Category_Id == null || p.Animal_Type!.Category_Id == @params.Category_Id) &&
                (string.IsNullOrEmpty(@params.Search) || p.Name.ToLower().Contains(@params.Search.ToLower())))
        {
            Add_Include(p => p.Animal_Type!);
            Add_Include(p => p.Animal_Type!.Category!);
            Add_Include(p => p.Seller!);

            switch (@params.Sort)
            {
                case "name_desc": Add_OrderByDesc(p => p.Name); break;
                case "price_asc": Add_OrderBy(p => p.Price); break;
                case "price_desc": Add_OrderByDesc(p => p.Price); break;
                default: Add_OrderBy(p => p.Name); break;
            }

            Apply_Pagination(
                (@params.Page_Index - 1) * @params.Page_Size,
                @params.Page_Size);
        }

        /// <summary>Get by id with all details.</summary>
        public Product_Spec(int id)
            : base(p => p.Product_Id == id && !p.Is_Deleted)
        {
            Add_Include(p => p.Animal_Type!);
            Add_Include(p => p.Animal_Type!.Category!);
            Add_Include(p => p.Seller!);
        }
    }
}
