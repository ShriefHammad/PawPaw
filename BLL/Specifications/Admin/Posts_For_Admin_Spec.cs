using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Admin
{
    public class Posts_For_Admin_Spec : BaseSpecification<Post>
    {
        public Posts_For_Admin_Spec(Admin_Post_Params @params)
            : base(p =>
                (@params.Include_Deleted || !p.Is_Deleted) &&
                (@params.User_Id == null || p.User_Id == @params.User_Id))
        {
            Add_Include(p => p.User!);
            Add_Include(p => p.Post_Likes);
            Add_Include(p => p.Comments);
            Add_OrderByDesc(p => p.Created_At);
            Apply_Pagination(
                (@params.Page_Index - 1) * @params.Page_Size,
                @params.Page_Size);
        }
    }
}
