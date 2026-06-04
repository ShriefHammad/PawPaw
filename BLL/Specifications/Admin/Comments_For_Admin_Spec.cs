using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Admin
{
    public class Comments_For_Admin_Spec : BaseSpecification<Comment>
    {
        public Comments_For_Admin_Spec(Admin_Comment_Params @params)
            : base(c =>
                (@params.Include_Deleted || !c.Is_Deleted) &&
                (@params.Post_Id == null || c.Post_Id == @params.Post_Id) &&
                (@params.User_Id == null || c.User_Id == @params.User_Id))
        {
            Add_Include(c => c.User!);
            Add_Include(c => c.Comment_Likes);
            Add_OrderByDesc(c => c.Created_At);
            Apply_Pagination(
                (@params.Page_Index - 1) * @params.Page_Size,
                @params.Page_Size);
        }
    }
}
