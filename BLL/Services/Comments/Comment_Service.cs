using AutoMapper;
using BLL.Specifications.Admin;
using BLL.Specifications.Comments;
using Core.Dtos.Comments;
using Core.Dtos.Common;
using Core.Interfaces;
using Core.Params;
using Core.Result;
using DAL.Models;

namespace BLL.Services.Comments
{
    public class Comment_Service : IComment_Service
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IFile_Service _file_Service;

        public Comment_Service(IUnitOfWork uow, IMapper mapper, IFile_Service file_Service)
        {
            _uow = uow;
            _mapper = mapper;
            _file_Service = file_Service;
        }

        public async Task<Service_Result<Paginated_Result<Comment_Response_Dto>>> Get_For_Post_Async(
            int postId, Comment_Params commentParams, string currentUserId)
        {
            var post = await _uow.Repository<Post>().Get_By_Id_Async(postId);
            if (post is null || post.Is_Deleted)
                return Service_Result<Paginated_Result<Comment_Response_Dto>>.Failure("Post not found.", 404);

            var spec = new Comment_With_Likes_Spec(postId, commentParams);
            var comments = await _uow.Repository<Comment>().Get_All_With_Spec_Async(spec);

            var count_Spec = new Comment_Count_Spec(postId);
            var total = await _uow.Repository<Comment>().Count_Async(count_Spec);

            var data = comments.Select(c =>
            {
                var dto = _mapper.Map<Comment_Response_Dto>(c);
                dto.Is_Liked_By_Current_User = c.Comment_Likes
                    .Any(l => !l.Is_Deleted && l.User_Id == currentUserId);
                return dto;
            }).ToList();

            var paginated = new Paginated_Result<Comment_Response_Dto>
            {
                Total_Count = total,
                Page_Index = commentParams.Page_Index,
                Page_Size = commentParams.Page_Size,
                Data = data
            };

            return Service_Result<Paginated_Result<Comment_Response_Dto>>.Success(paginated);
        }

        public async Task<Service_Result<Comment_Response_Dto>> Create_Async(
            int postId, Comment_Create_Dto dto, string currentUserId)
        {
            var post = await _uow.Repository<Post>().Get_By_Id_Async(postId);
            if (post is null || post.Is_Deleted)
                return Service_Result<Comment_Response_Dto>.Failure("Post not found.", 404);

            if (string.IsNullOrWhiteSpace(dto.Content) && string.IsNullOrWhiteSpace(dto.Photo))
                return Service_Result<Comment_Response_Dto>.Failure(
                    "A comment must contain text or a photo.", 400);

            var comment = new Comment
            {
                Post_Id = postId,
                User_Id = currentUserId,
                Content = dto.Content,
                Photo = dto.Photo,
                Created_At = DateTime.UtcNow
            };

            await _uow.Repository<Comment>().Add_Async(comment);
            await _uow.Complete_Async();

            var saved = await _uow.Repository<Comment>()
                .Get_By_Id_With_Spec_Async(new Comment_With_Likes_Spec(comment.Comment_Id, true));

            return Service_Result<Comment_Response_Dto>.Success(
                _mapper.Map<Comment_Response_Dto>(saved!), 201);
        }

        public async Task<Service_Result<Comment_Response_Dto>> Update_Async(
            int commentId, Comment_Update_Dto dto, string currentUserId)
        {
            var comment = await _uow.Repository<Comment>()
                .Get_By_Id_With_Spec_Async(new Comment_With_Likes_Spec(commentId, true));

            if (comment is null)
                return Service_Result<Comment_Response_Dto>.Failure("Comment not found.", 404);

            if (comment.User_Id != currentUserId)
                return Service_Result<Comment_Response_Dto>.Failure("You can only edit your own comments.", 403);

            if (dto.Content is not null) comment.Content = dto.Content;

            if (dto.Photo is not null)
            {
                _file_Service.Delete(comment.Photo);
                comment.Photo = dto.Photo;
            }
            else if (dto.Remove_Photo)
            {
                _file_Service.Delete(comment.Photo);
                comment.Photo = null;
            }

            _uow.Repository<Comment>().Update(comment);
            await _uow.Complete_Async();

            var refreshed = await _uow.Repository<Comment>()
                .Get_By_Id_With_Spec_Async(new Comment_With_Likes_Spec(commentId, true));
            var response = _mapper.Map<Comment_Response_Dto>(refreshed!);
            response.Is_Liked_By_Current_User = refreshed!.Comment_Likes
                .Any(l => !l.Is_Deleted && l.User_Id == currentUserId);

            return Service_Result<Comment_Response_Dto>.Success(response);
        }

        public async Task<Service_Result<bool>> Delete_Async(int commentId, string currentUserId)
        {
            var comment = await _uow.Repository<Comment>().Get_By_Id_Async(commentId);

            if (comment is null || comment.Is_Deleted)
                return Service_Result<bool>.Failure("Comment not found.", 404);

            if (comment.User_Id != currentUserId)
                return Service_Result<bool>.Failure("You can only delete your own comments.", 403);

            comment.Is_Deleted = true;
            _uow.Repository<Comment>().Update(comment);
            await _uow.Complete_Async();

            return Service_Result<bool>.Success(true);
        }

        public async Task<Paginated_Result<Comment_Response_Dto>> Get_All_For_Admin_Async(Admin_Comment_Params @params)
        {
            var spec = new Comments_For_Admin_Spec(@params);
            var comments = await _uow.Repository<Comment>().Get_All_With_Spec_Async(spec);

            var count_Spec = new Comments_For_Admin_Count_Spec(@params);
            var total = await _uow.Repository<Comment>().Count_Async(count_Spec);

            var data = comments
                .Select(c => _mapper.Map<Comment_Response_Dto>(c))
                .ToList();

            return new Paginated_Result<Comment_Response_Dto>
            {
                Total_Count = total,
                Page_Index = @params.Page_Index,
                Page_Size = @params.Page_Size,
                Data = data
            };
        }

        public async Task<Service_Result<bool>> Delete_As_Admin_Async(int commentId)
        {
            var comment = await _uow.Repository<Comment>().Get_By_Id_Async(commentId);

            if (comment is null || comment.Is_Deleted)
                return Service_Result<bool>.Failure("Comment not found.", 404);

            comment.Is_Deleted = true;
            _uow.Repository<Comment>().Update(comment);
            await _uow.Complete_Async();

            return Service_Result<bool>.Success(true);
        }
    }
}
