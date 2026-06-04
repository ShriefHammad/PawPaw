using AutoMapper;
using BLL.Specifications.Admin;
using BLL.Specifications.Posts;
using Core.Dtos.Common;
using Core.Dtos.Posts;
using Core.Interfaces;
using Core.Params;
using Core.Result;
using DAL.Models;

namespace BLL.Services.Posts
{
    public class Post_Service : IPost_Service
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IFile_Service _file_Service;

        public Post_Service(IUnitOfWork uow, IMapper mapper, IFile_Service file_Service)
        {
            _uow = uow;
            _mapper = mapper;
            _file_Service = file_Service;
        }

        public async Task<Paginated_Result<Post_Response_Dto>> Get_All_Async(
            Post_Params postParams, string currentUserId)
        {
            var spec = new Post_With_Counts_Spec(postParams);
            var posts = await _uow.Repository<Post>().Get_All_With_Spec_Async(spec);

            var count_Spec = new Post_Count_Spec(postParams);
            var total = await _uow.Repository<Post>().Count_Async(count_Spec);

            var data = posts.Select(p =>
            {
                var dto = _mapper.Map<Post_Response_Dto>(p);
                dto.Is_Liked_By_Current_User = p.Post_Likes
                    .Any(l => !l.Is_Deleted && l.User_Id == currentUserId);
                return dto;
            }).ToList();

            return new Paginated_Result<Post_Response_Dto>
            {
                Total_Count = total,
                Page_Index = postParams.Page_Index,
                Page_Size = postParams.Page_Size,
                Data = data
            };
        }

        public async Task<Service_Result<Post_Response_Dto>> Get_By_Id_Async(int id, string currentUserId)
        {
            var spec = new Post_With_Counts_Spec(id);
            var post = await _uow.Repository<Post>().Get_By_Id_With_Spec_Async(spec);

            if (post is null)
                return Service_Result<Post_Response_Dto>.Failure("Post not found.", 404);

            var dto = _mapper.Map<Post_Response_Dto>(post);
            dto.Is_Liked_By_Current_User = post.Post_Likes
                .Any(l => !l.Is_Deleted && l.User_Id == currentUserId);

            return Service_Result<Post_Response_Dto>.Success(dto);
        }

        public async Task<Service_Result<Post_Response_Dto>> Create_Async(
            Post_Create_Dto dto, string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(dto.Content) &&
                string.IsNullOrWhiteSpace(dto.Photo) &&
                string.IsNullOrWhiteSpace(dto.Video))
            {
                return Service_Result<Post_Response_Dto>.Failure(
                    "A post must contain at least content, a photo, or a video.", 400);
            }

            var post = new Post
            {
                User_Id = currentUserId,
                Content = dto.Content,
                Photo = dto.Photo,
                Video = dto.Video,
                Created_At = DateTime.UtcNow
            };

            await _uow.Repository<Post>().Add_Async(post);
            await _uow.Complete_Async();

            var spec = new Post_With_Counts_Spec(post.Post_Id);
            var saved = await _uow.Repository<Post>().Get_By_Id_With_Spec_Async(spec);
            var response = _mapper.Map<Post_Response_Dto>(saved!);

            return Service_Result<Post_Response_Dto>.Success(response, 201);
        }

        public async Task<Service_Result<Post_Response_Dto>> Update_Async(
            int id, Post_Update_Dto dto, string currentUserId)
        {
            var spec = new Post_With_Counts_Spec(id);
            var post = await _uow.Repository<Post>().Get_By_Id_With_Spec_Async(spec);

            if (post is null)
                return Service_Result<Post_Response_Dto>.Failure("Post not found.", 404);

            if (post.User_Id != currentUserId)
                return Service_Result<Post_Response_Dto>.Failure("You can only edit your own posts.", 403);

            if (dto.Content is not null) post.Content = dto.Content;

            if (dto.Photo is not null)
            {
                _file_Service.Delete(post.Photo);
                post.Photo = dto.Photo;
            }
            else if (dto.Remove_Photo)
            {
                _file_Service.Delete(post.Photo);
                post.Photo = null;
            }

            if (dto.Video is not null)
            {
                _file_Service.Delete(post.Video);
                post.Video = dto.Video;
            }
            else if (dto.Remove_Video)
            {
                _file_Service.Delete(post.Video);
                post.Video = null;
            }

            _uow.Repository<Post>().Update(post);
            await _uow.Complete_Async();

            var refreshed = await _uow.Repository<Post>()
                .Get_By_Id_With_Spec_Async(new Post_With_Counts_Spec(id));
            var response = _mapper.Map<Post_Response_Dto>(refreshed!);
            response.Is_Liked_By_Current_User = refreshed!.Post_Likes
                .Any(l => !l.Is_Deleted && l.User_Id == currentUserId);

            return Service_Result<Post_Response_Dto>.Success(response);
        }

        public async Task<Service_Result<bool>> Delete_Async(int id, string currentUserId)
        {
            var post = await _uow.Repository<Post>()
                .Get_By_Id_With_Spec_Async(new Post_With_Counts_Spec(id));

            if (post is null)
                return Service_Result<bool>.Failure("Post not found.", 404);

            if (post.User_Id != currentUserId)
                return Service_Result<bool>.Failure("You can only delete your own posts.", 403);

            post.Is_Deleted = true;
            _uow.Repository<Post>().Update(post);
            await _uow.Complete_Async();

            return Service_Result<bool>.Success(true);
        }

        public async Task<Paginated_Result<Post_Response_Dto>> Get_All_For_Admin_Async(Admin_Post_Params @params)
        {
            var spec = new Posts_For_Admin_Spec(@params);
            var posts = await _uow.Repository<Post>().Get_All_With_Spec_Async(spec);

            var count_Spec = new Posts_For_Admin_Count_Spec(@params);
            var total = await _uow.Repository<Post>().Count_Async(count_Spec);

            var data = posts
                .Select(p => _mapper.Map<Post_Response_Dto>(p))
                .ToList();

            return new Paginated_Result<Post_Response_Dto>
            {
                Total_Count = total,
                Page_Index = @params.Page_Index,
                Page_Size = @params.Page_Size,
                Data = data
            };
        }

        public async Task<Service_Result<bool>> Delete_As_Admin_Async(int id)
        {
            var post = await _uow.Repository<Post>().Get_By_Id_Async(id);

            if (post is null || post.Is_Deleted)
                return Service_Result<bool>.Failure("Post not found.", 404);

            post.Is_Deleted = true;
            _uow.Repository<Post>().Update(post);
            await _uow.Complete_Async();

            return Service_Result<bool>.Success(true);
        }
    }
}
