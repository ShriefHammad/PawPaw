using AutoMapper;
using BLL.Specifications.Likes;
using Core.Dtos.Common;
using Core.Interfaces;
using Core.Result;
using DAL.Models;

namespace BLL.Services.Likes
{
    public class Comment_Like_Service : IComment_Like_Service
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public Comment_Like_Service(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<Service_Result<bool>> Like_Async(int commentId, string currentUserId)
        {
            var comment = await _uow.Repository<Comment>().Get_By_Id_Async(commentId);
            if (comment is null || comment.Is_Deleted)
                return Service_Result<bool>.Failure("Comment not found.", 404);

            var existing = await _uow.Repository<Comment_Like>()
                .Get_By_Id_With_Spec_Async(new Comment_Like_By_User_Spec(commentId, currentUserId));

            if (existing is null)
            {
                await _uow.Repository<Comment_Like>().Add_Async(new Comment_Like
                {
                    Comment_Id = commentId,
                    User_Id = currentUserId,
                    Created_At = DateTime.UtcNow,
                    Is_Deleted = false
                });
            }
            else if (existing.Is_Deleted)
            {
                existing.Is_Deleted = false;
                existing.Created_At = DateTime.UtcNow;
                _uow.Repository<Comment_Like>().Update(existing);
            }
            else
            {
                return Service_Result<bool>.Failure("You already liked this comment.", 409);
            }

            await _uow.Complete_Async();
            return Service_Result<bool>.Success(true);
        }

        public async Task<Service_Result<bool>> Unlike_Async(int commentId, string currentUserId)
        {
            var existing = await _uow.Repository<Comment_Like>()
                .Get_By_Id_With_Spec_Async(new Comment_Like_By_User_Spec(commentId, currentUserId));

            if (existing is null || existing.Is_Deleted)
                return Service_Result<bool>.Failure("You haven't liked this comment.", 404);

            existing.Is_Deleted = true;
            _uow.Repository<Comment_Like>().Update(existing);
            await _uow.Complete_Async();

            return Service_Result<bool>.Success(true);
        }

        public async Task<Service_Result<IReadOnlyList<User_Summary_Dto>>> Get_Likers_Async(int commentId)
        {
            var comment = await _uow.Repository<Comment>().Get_By_Id_Async(commentId);
            if (comment is null || comment.Is_Deleted)
                return Service_Result<IReadOnlyList<User_Summary_Dto>>.Failure("Comment not found.", 404);

            var likes = await _uow.Repository<Comment_Like>()
                .Get_All_With_Spec_Async(new Comment_Likers_Spec(commentId));

            var data = _mapper.Map<IReadOnlyList<User_Summary_Dto>>(likes);
            return Service_Result<IReadOnlyList<User_Summary_Dto>>.Success(data);
        }
    }
}
