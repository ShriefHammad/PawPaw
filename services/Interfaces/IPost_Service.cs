using Core.Dtos.Common;
using Core.Dtos.Posts;
using Core.Params;
using Core.Result;

namespace Core.Interfaces
{
    public interface IPost_Service
    {
        Task<Paginated_Result<Post_Response_Dto>> Get_All_Async(Post_Params postParams, string currentUserId);

        Task<Service_Result<Post_Response_Dto>> Get_By_Id_Async(int id, string currentUserId);

        Task<Service_Result<Post_Response_Dto>> Create_Async(Post_Create_Dto dto, string currentUserId);

        Task<Service_Result<Post_Response_Dto>> Update_Async(int id, Post_Update_Dto dto, string currentUserId);

        Task<Service_Result<bool>> Delete_Async(int id, string currentUserId);

        // Admin: see all posts (optionally including soft-deleted) and delete any post.
        Task<Paginated_Result<Post_Response_Dto>> Get_All_For_Admin_Async(Admin_Post_Params @params);

        Task<Service_Result<bool>> Delete_As_Admin_Async(int id);
    }
}
