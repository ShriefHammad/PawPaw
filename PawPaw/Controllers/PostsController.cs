using Core.Dtos.Posts;
using Core.Interfaces;
using Core.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers
{
    [Route("api/posts")]
    [Authorize]
    public class PostsController : PawPaw_Api_Controller
    {
        private readonly IPost_Service _post_Service;
        private readonly IFile_Service _file_Service;

        public PostsController(IPost_Service post_Service, IFile_Service file_Service)
        {
            _post_Service = post_Service;
            _file_Service = file_Service;
        }

        /// <summary>Returns the global feed (newest first). Supports pagination and optional ?user_id= filter.</summary>
        [HttpGet]
        public async Task<IActionResult> Get_All([FromQuery] Post_Params postParams)
        {
            var current_User_Id = Get_Current_User_Id() ?? string.Empty;
            var result = await _post_Service.Get_All_Async(postParams, current_User_Id);
            return Ok(result);
        }

        /// <summary>Returns a single post with likes_count and comments_count.</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get_By_Id(int id)
        {
            var current_User_Id = Get_Current_User_Id() ?? string.Empty;
            var result = await _post_Service.Get_By_Id_Async(id, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>
        /// Creates a new post. Accepts multipart/form-data with optional Photo and Video files.
        /// </summary>
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create(
            [FromForm] string? content,
            IFormFile? photo,
            IFormFile? video)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var dto = new Post_Create_Dto { Content = content };

            if (photo is { Length: > 0 })
            {
                using var stream = photo.OpenReadStream();
                dto.Photo = await _file_Service.Save_Async(stream, photo.FileName, "posts");
            }

            if (video is { Length: > 0 })
            {
                using var stream = video.OpenReadStream();
                dto.Video = await _file_Service.Save_Async(stream, video.FileName, "posts");
            }

            var result = await _post_Service.Create_Async(dto, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return StatusCode(201, result.Data);
        }

        /// <summary>Updates the caller's own post. Photo and Video can be replaced or removed.</summary>
        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] string? content,
            IFormFile? photo,
            IFormFile? video,
            [FromForm] bool remove_photo = false,
            [FromForm] bool remove_video = false)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var dto = new Post_Update_Dto
            {
                Content = content,
                Remove_Photo = remove_photo,
                Remove_Video = remove_video
            };

            if (photo is { Length: > 0 })
            {
                using var stream = photo.OpenReadStream();
                dto.Photo = await _file_Service.Save_Async(stream, photo.FileName, "posts");
            }

            if (video is { Length: > 0 })
            {
                using var stream = video.OpenReadStream();
                dto.Video = await _file_Service.Save_Async(stream, video.FileName, "posts");
            }

            var result = await _post_Service.Update_Async(id, dto, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>Soft-deletes the caller's own post.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var result = await _post_Service.Delete_Async(id, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Post deleted successfully." });
        }
    }
}
