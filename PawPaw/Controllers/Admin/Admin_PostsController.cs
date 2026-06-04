using Core.Interfaces;
using Core.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers.Admin
{
    [Route("api/admin/posts")]
    [Authorize(Roles = "Admin")]
    public class Admin_PostsController : PawPaw_Api_Controller
    {
        private readonly IPost_Service _post_Service;

        public Admin_PostsController(IPost_Service post_Service)
        {
            _post_Service = post_Service;
        }

        /// <summary>Returns all posts (paginated). Filters: ?user_id=, ?include_deleted=true.</summary>
        [HttpGet]
        public async Task<IActionResult> Get_All([FromQuery] Admin_Post_Params @params)
        {
            var result = await _post_Service.Get_All_For_Admin_Async(@params);
            return Ok(result);
        }

        /// <summary>Soft-deletes any post regardless of ownership.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _post_Service.Delete_As_Admin_Async(id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Post deleted successfully." });
        }
    }
}
