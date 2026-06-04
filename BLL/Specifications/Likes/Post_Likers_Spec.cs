using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Likes
{
    public class Post_Likers_Spec : BaseSpecification<Post_Like>
    {
        public Post_Likers_Spec(int postId)
            : base(pl => pl.Post_Id == postId && !pl.Is_Deleted)
        {
            Add_Include(pl => pl.User!);
            Add_OrderByDesc(pl => pl.Created_At);
        }
    }
}
