using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Marketplace
{
    public class Orders_For_User_Spec : BaseSpecification<Order>
    {
        /// <summary>All orders for a user, newest first, with Product eager-loaded.</summary>
        public Orders_For_User_Spec(string user_id)
            : base(o => o.User_Id == user_id)
        {
            Add_Include(o => o.Product!);
            Add_OrderByDesc(o => o.Created_At);
        }

        /// <summary>Single order owned by the user with Product eager-loaded.</summary>
        public Orders_For_User_Spec(int order_id, string user_id)
            : base(o => o.Order_Id == order_id && o.User_Id == user_id)
        {
            Add_Include(o => o.Product!);
        }
    }
}
