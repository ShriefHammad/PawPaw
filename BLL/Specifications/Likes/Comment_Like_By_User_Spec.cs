using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Likes
{
    /// <summary>
    /// Locates an existing Comment_Like row by its composite key (Comment_Id, User_Id).
    /// </summary>
    public class Comment_Like_By_User_Spec : BaseSpecification<Comment_Like>
    {
        public Comment_Like_By_User_Spec(int commentId, string userId)
            : base(cl => cl.Comment_Id == commentId && cl.User_Id == userId)
        {
        }
    }
}
