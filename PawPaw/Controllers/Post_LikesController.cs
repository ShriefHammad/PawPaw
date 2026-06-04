using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers
{
    [Route("api/posts/{postId:int}")]
    [Authorize]
    public class Post_LikesController : PawPaw_Api_Controller
    {
        private readonly IPost_Like_Service _post_Like_Service;

        public Post_LikesController(IPost_Like_Service post_Like_Service)
        {
            _post_Like_Service = post_Like_Service;
        }

        /// <summary>Likes a post for the caller. Idempotent revival of soft-deleted likes.</summary>
        [HttpPost("like")]
        public async Task<IActionResult> Like(int postId)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null) return Unauthorized();

            var result = await _post_Like_Service.Like_Async(postId, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Post liked." });
        }

        /// <summary>Removes the caller's like (soft delete).</summary>
        [HttpDelete("like")]
        public async Task<IActionResult> Unlike(int postId)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null) return Unauthorized();

            var result = await _post_Like_Service.Unlike_Async(postId, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Post unliked." });
        }

        /// <summary>Returns all users who have liked this post.</summary>
        [HttpGet("likes")]
        public async Task<IActionResult> Get_Likers(int postId)
        {
            var result = await _post_Like_Service.Get_Likers_Async(postId);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}
