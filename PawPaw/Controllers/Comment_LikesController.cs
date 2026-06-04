using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers
{
    [Route("api/comments/{commentId:int}")]
    [Authorize]
    public class Comment_LikesController : PawPaw_Api_Controller
    {
        private readonly IComment_Like_Service _comment_Like_Service;

        public Comment_LikesController(IComment_Like_Service comment_Like_Service)
        {
            _comment_Like_Service = comment_Like_Service;
        }

        /// <summary>Likes a comment for the caller. Idempotent revival of soft-deleted likes.</summary>
        [HttpPost("like")]
        public async Task<IActionResult> Like(int commentId)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null) return Unauthorized();

            var result = await _comment_Like_Service.Like_Async(commentId, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Comment liked." });
        }

        /// <summary>Removes the caller's like (soft delete).</summary>
        [HttpDelete("like")]
        public async Task<IActionResult> Unlike(int commentId)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null) return Unauthorized();

            var result = await _comment_Like_Service.Unlike_Async(commentId, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Comment unliked." });
        }

        /// <summary>Returns all users who have liked this comment.</summary>
        [HttpGet("likes")]
        public async Task<IActionResult> Get_Likers(int commentId)
        {
            var result = await _comment_Like_Service.Get_Likers_Async(commentId);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}
