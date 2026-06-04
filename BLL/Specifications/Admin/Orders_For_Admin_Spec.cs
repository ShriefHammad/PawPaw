using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Admin
{
    public class Orders_For_Admin_Spec : BaseSpecification<Order>
    {
        public Orders_For_Admin_Spec(Admin_Order_Params @params)
            : base(o =>
                (@params.User_Id == null || o.User_Id == @params.User_Id) &&
                (@params.Status == null || o.Status == @params.Status))
        {
            Add_Include(o => o.User!);
            Add_Include(o => o.Product!);
            Add_OrderByDesc(o => o.Created_At);
            Apply_Pagination(
                (@params.Page_Index - 1) * @params.Page_Size,
                @params.Page_Size);
        }

        public Orders_For_Admin_Spec(int order_id)
            : base(o => o.Order_Id == order_id)
        {
            Add_Include(o => o.User!);
            Add_Include(o => o.Product!);
        }
    }
}
