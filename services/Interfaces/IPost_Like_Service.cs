using Core.Dtos.Common;
using Core.Result;

namespace Core.Interfaces
{
    public interface IPost_Like_Service
    {
        Task<Service_Result<bool>> Like_Async(int postId, string currentUserId);

        Task<Service_Result<bool>> Unlike_Async(int postId, string currentUserId);

        Task<Service_Result<IReadOnlyList<User_Summary_Dto>>> Get_Likers_Async(int postId);
    }
}
