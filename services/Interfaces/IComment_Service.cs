using Core.Dtos.Comments;
using Core.Dtos.Common;
using Core.Params;
using Core.Result;

namespace Core.Interfaces
{
    public interface IComment_Service
    {
        Task<Service_Result<Paginated_Result<Comment_Response_Dto>>> Get_For_Post_Async(
            int postId, Comment_Params commentParams, string currentUserId);

        Task<Service_Result<Comment_Response_Dto>> Create_Async(
            int postId, Comment_Create_Dto dto, string currentUserId);

        Task<Service_Result<Comment_Response_Dto>> Update_Async(
            int commentId, Comment_Update_Dto dto, string currentUserId);

        Task<Service_Result<bool>> Delete_Async(int commentId, string currentUserId);

        // Admin: see all comments (optionally including soft-deleted) and delete any comment.
        Task<Paginated_Result<Comment_Response_Dto>> Get_All_For_Admin_Async(Admin_Comment_Params @params);

        Task<Service_Result<bool>> Delete_As_Admin_Async(int commentId);
    }
}
