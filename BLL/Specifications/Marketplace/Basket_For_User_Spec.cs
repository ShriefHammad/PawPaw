using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Marketplace
{
    public class Basket_For_User_Spec : BaseSpecification<Basket>
    {
        /// <summary>Get all active basket items for a user with their products eager-loaded.</summary>
        public Basket_For_User_Spec(string user_id)
            : base(b => b.User_Id == user_id && !b.Is_Deleted)
        {
            Add_Include(b => b.Product!);
            Add_OrderBy(b => b.Added_At);
        }

        /// <summary>Get a single basket item by user + product.</summary>
        public Basket_For_User_Spec(string user_id, int product_id)
            : base(b => b.User_Id == user_id && b.Product_Id == product_id && !b.Is_Deleted)
        {
            Add_Include(b => b.Product!);
        }
    }
}
