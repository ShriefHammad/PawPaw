using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Likes
{
    /// <summary>
    /// Locates an existing Post_Like row by its composite key (Post_Id, User_Id),
    /// regardless of soft-delete state \u2014 the service decides whether to revive or reject.
    /// </summary>
    public class Post_Like_By_User_Spec : BaseSpecification<Post_Like>
    {
        public Post_Like_By_User_Spec(int postId, string userId)
            : base(pl => pl.Post_Id == postId && pl.User_Id == userId)
        {
        }
    }
}
