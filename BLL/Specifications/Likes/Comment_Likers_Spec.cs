using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Likes
{
    public class Comment_Likers_Spec : BaseSpecification<Comment_Like>
    {
        public Comment_Likers_Spec(int commentId)
            : base(cl => cl.Comment_Id == commentId && !cl.Is_Deleted)
        {
            Add_Include(cl => cl.User!);
            Add_OrderByDesc(cl => cl.Created_At);
        }
    }
}
