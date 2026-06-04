using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Admin
{
    public class Orders_For_Admin_Count_Spec : BaseSpecification<Order>
    {
        public Orders_For_Admin_Count_Spec(Admin_Order_Params @params)
            : base(o =>
                (@params.User_Id == null || o.User_Id == @params.User_Id) &&
                (@params.Status == null || o.Status == @params.Status))
        {
        }
    }
}
