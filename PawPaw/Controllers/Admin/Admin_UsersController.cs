using Core.Dtos.Admin;
using Core.Interfaces;
using Core.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers.Admin
{
    [Route("api/admin/users")]
    [Authorize(Roles = "Admin")]
    public class Admin_UsersController : PawPaw_Api_Controller
    {
        private readonly IAdmin_User_Service _admin_User_Service;

        public Admin_UsersController(IAdmin_User_Service admin_User_Service)
        {
            _admin_User_Service = admin_User_Service;
        }

        /// <summary>
        /// Returns a paginated list of all users.
        /// Filters: ?search=, ?role=Admin|User, ?user_type=Vet|Pet_Owner|User, ?include_deleted=true
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Get_All([FromQuery] Admin_User_Params @params)
        {
            var result = await _admin_User_Service.Get_All_Async(@params);
            return Ok(result);
        }

        /// <summary>Returns a single user with roles, lock state, and Vet info if applicable.</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get_By_Id(string id)
        {
            var result = await _admin_User_Service.Get_By_Id_Async(id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>Updates a user's profile fields. Vet-specific fields are applied only if the user is a Vet.</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] Admin_User_Update_Dto dto)
        {
            var result = await _admin_User_Service.Update_Async(id, dto);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>Soft-deletes a user (sets Is_Deleted = true). Cannot delete your own admin account.</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var acting = Get_Current_User_Id();
            if (acting is null) return Unauthorized();

            var result = await _admin_User_Service.Delete_Async(id, acting);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "User deleted successfully." });
        }

        /// <summary>Bans a user (locks the account indefinitely).</summary>
        [HttpPut("{id}/ban")]
        public async Task<IActionResult> Ban(string id)
        {
            var acting = Get_Current_User_Id();
            if (acting is null) return Unauthorized();

            var result = await _admin_User_Service.Ban_Async(id, acting);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "User banned." });
        }

        /// <summary>Unbans a user (clears the lockout end date).</summary>
        [HttpPut("{id}/unban")]
        public async Task<IActionResult> Unban(string id)
        {
            var result = await _admin_User_Service.Unban_Async(id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "User unbanned." });
        }

        /// <summary>Changes a user's role. Allowed values: "Admin" or "User".</summary>
        [HttpPut("{id}/role")]
        public async Task<IActionResult> Change_Role(string id, [FromBody] Admin_User_Role_Update_Dto dto)
        {
            var acting = Get_Current_User_Id();
            if (acting is null) return Unauthorized();

            var result = await _admin_User_Service.Change_Role_Async(id, dto, acting);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}
