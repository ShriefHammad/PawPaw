using Core.Interfaces;
using Core.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers.Admin
{
    [Route("api/admin/comments")]
    [Authorize(Roles = "Admin")]
    public class Admin_CommentsController : PawPaw_Api_Controller
    {
        private readonly IComment_Service _comment_Service;

        public Admin_CommentsController(IComment_Service comment_Service)
        {
            _comment_Service = comment_Service;
        }

        /// <summary>Returns all comments (paginated). Filters: ?post_id=, ?user_id=, ?include_deleted=true.</summary>
        [HttpGet]
        public async Task<IActionResult> Get_All([FromQuery] Admin_Comment_Params @params)
        {
            var result = await _comment_Service.Get_All_For_Admin_Async(@params);
            return Ok(result);
        }

        /// <summary>Soft-deletes any comment regardless of ownership.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _comment_Service.Delete_As_Admin_Async(id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Comment deleted successfully." });
        }
    }
}
