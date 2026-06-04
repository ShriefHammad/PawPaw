using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Comments
{
    public class Comment_Count_Spec : BaseSpecification<Comment>
    {
        public Comment_Count_Spec(int postId)
            : base(c => c.Post_Id == postId && !c.Is_Deleted)
        {
        }
    }
}
