using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Comments
{
    public class Comment_With_Likes_Spec : BaseSpecification<Comment>
    {
        /// <summary>For GET comments by post id \u2014 paginated, with author + likes.</summary>
        public Comment_With_Likes_Spec(int postId, Comment_Params commentParams)
            : base(c => c.Post_Id == postId && !c.Is_Deleted)
        {
            Add_Include(c => c.User!);
            Add_Include(c => c.Comment_Likes);
            Add_OrderByDesc(c => c.Created_At);
            Apply_Pagination(
                (commentParams.Page_Index - 1) * commentParams.Page_Size,
                commentParams.Page_Size);
        }

        /// <summary>For GET single comment by id with full author + like data.</summary>
        public Comment_With_Likes_Spec(int commentId, bool _ = true)
            : base(c => c.Comment_Id == commentId && !c.Is_Deleted)
        {
            Add_Include(c => c.User!);
            Add_Include(c => c.Comment_Likes);
        }
    }
}
