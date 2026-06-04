using AutoMapper;
using BLL.Specifications.Likes;
using Core.Dtos.Common;
using Core.Interfaces;
using Core.Result;
using DAL.Models;

namespace BLL.Services.Likes
{
    public class Post_Like_Service : IPost_Like_Service
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public Post_Like_Service(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<Service_Result<bool>> Like_Async(int postId, string currentUserId)
        {
            var post = await _uow.Repository<Post>().Get_By_Id_Async(postId);
            if (post is null || post.Is_Deleted)
                return Service_Result<bool>.Failure("Post not found.", 404);

            var existing = await _uow.Repository<Post_Like>()
                .Get_By_Id_With_Spec_Async(new Post_Like_By_User_Spec(postId, currentUserId));

            if (existing is null)
            {
                await _uow.Repository<Post_Like>().Add_Async(new Post_Like
                {
                    Post_Id = postId,
                    User_Id = currentUserId,
                    Created_At = DateTime.UtcNow,
                    Is_Deleted = false
                });
            }
            else if (existing.Is_Deleted)
            {
                existing.Is_Deleted = false;
                existing.Created_At = DateTime.UtcNow;
                _uow.Repository<Post_Like>().Update(existing);
            }
            else
            {
                return Service_Result<bool>.Failure("You already liked this post.", 409);
            }

            await _uow.Complete_Async();
            return Service_Result<bool>.Success(true);
        }

        public async Task<Service_Result<bool>> Unlike_Async(int postId, string currentUserId)
        {
            var existing = await _uow.Repository<Post_Like>()
                .Get_By_Id_With_Spec_Async(new Post_Like_By_User_Spec(postId, currentUserId));

            if (existing is null || existing.Is_Deleted)
                return Service_Result<bool>.Failure("You haven't liked this post.", 404);

            existing.Is_Deleted = true;
            _uow.Repository<Post_Like>().Update(existing);
            await _uow.Complete_Async();

            return Service_Result<bool>.Success(true);
        }

        public async Task<Service_Result<IReadOnlyList<User_Summary_Dto>>> Get_Likers_Async(int postId)
        {
            var post = await _uow.Repository<Post>().Get_By_Id_Async(postId);
            if (post is null || post.Is_Deleted)
                return Service_Result<IReadOnlyList<User_Summary_Dto>>.Failure("Post not found.", 404);

            var likes = await _uow.Repository<Post_Like>()
                .Get_All_With_Spec_Async(new Post_Likers_Spec(postId));

            var data = _mapper.Map<IReadOnlyList<User_Summary_Dto>>(likes);
            return Service_Result<IReadOnlyList<User_Summary_Dto>>.Success(data);
        }
    }
}
