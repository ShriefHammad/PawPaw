using Core.Dtos.Comments;
using Core.Interfaces;
using Core.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers
{
    [Route("api")]
    [Authorize]
    public class CommentsController : PawPaw_Api_Controller
    {
        private readonly IComment_Service _comment_Service;
        private readonly IFile_Service _file_Service;

        public CommentsController(IComment_Service comment_Service, IFile_Service file_Service)
        {
            _comment_Service = comment_Service;
            _file_Service = file_Service;
        }

        /// <summary>Returns the paginated comments for a post.</summary>
        [HttpGet("posts/{postId:int}/comments")]
        public async Task<IActionResult> Get_For_Post(int postId, [FromQuery] Comment_Params commentParams)
        {
            var current_User_Id = Get_Current_User_Id() ?? string.Empty;
            var result = await _comment_Service.Get_For_Post_Async(postId, commentParams, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>Adds a comment to a post. Optional photo via multipart upload.</summary>
        [HttpPost("posts/{postId:int}/comments")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create(
            int postId,
            [FromForm] string? content,
            IFormFile? photo)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null) return Unauthorized();

            var dto = new Comment_Create_Dto { Content = content };

            if (photo is { Length: > 0 })
            {
                using var stream = photo.OpenReadStream();
                dto.Photo = await _file_Service.Save_Async(stream, photo.FileName, "comments");
            }

            var result = await _comment_Service.Create_Async(postId, dto, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return StatusCode(201, result.Data);
        }

        /// <summary>Updates the caller's own comment.</summary>
        [HttpPut("comments/{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] string? content,
            IFormFile? photo,
            [FromForm] bool remove_photo = false)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null) return Unauthorized();

            var dto = new Comment_Update_Dto
            {
                Content = content,
                Remove_Photo = remove_photo
            };

            if (photo is { Length: > 0 })
            {
                using var stream = photo.OpenReadStream();
                dto.Photo = await _file_Service.Save_Async(stream, photo.FileName, "comments");
            }

            var result = await _comment_Service.Update_Async(id, dto, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>Soft-deletes the caller's own comment.</summary>
        [HttpDelete("comments/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null) return Unauthorized();

            var result = await _comment_Service.Delete_Async(id, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Comment deleted successfully." });
        }
    }
}
