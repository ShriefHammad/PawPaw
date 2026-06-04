using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Posts
{
    public class Post_With_Counts_Spec : BaseSpecification<Post>
    {
        /// <summary>For GET feed \u2014 paginated, filterable by author, includes author + likes (so we can compute counts).</summary>
        public Post_With_Counts_Spec(Post_Params postParams)
            : base(p =>
                !p.Is_Deleted &&
                (postParams.User_Id == null || p.User_Id == postParams.User_Id))
        {
            Add_Include(p => p.User!);
            Add_Include(p => p.Post_Likes);
            Add_Include(p => p.Comments);
            Add_OrderByDesc(p => p.Created_At);
            Apply_Pagination(
                (postParams.Page_Index - 1) * postParams.Page_Size,
                postParams.Page_Size);
        }

        /// <summary>For GET by id \u2014 single post with author + likes + comments (for count).</summary>
        public Post_With_Counts_Spec(int id)
            : base(p => p.Post_Id == id && !p.Is_Deleted)
        {
            Add_Include(p => p.User!);
            Add_Include(p => p.Post_Likes);
            Add_Include(p => p.Comments);
        }
    }
}
