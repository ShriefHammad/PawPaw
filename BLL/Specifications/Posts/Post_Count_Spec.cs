using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Posts
{
    public class Post_Count_Spec : BaseSpecification<Post>
    {
        public Post_Count_Spec(Post_Params postParams)
            : base(p =>
                !p.Is_Deleted &&
                (postParams.User_Id == null || p.User_Id == postParams.User_Id))
        {
        }
    }
}
