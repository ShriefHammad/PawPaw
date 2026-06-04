using Core.Dtos.Doctors;
using Core.Interfaces;
using Core.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers.Admin
{
    [Route("api/admin/doctors")]
    [Authorize(Roles = "Admin")]
    public class Admin_DoctorsController : PawPaw_Api_Controller
    {
        private readonly IDoctorService _doctor_Service;

        public Admin_DoctorsController(IDoctorService doctor_Service)
        {
            _doctor_Service = doctor_Service;
        }

        /// <summary>Returns all doctors (paginated). Use ?include_deleted=true to include soft-deleted.</summary>
        [HttpGet]
        public async Task<IActionResult> Get_All([FromQuery] Admin_Doctor_Params @params)
        {
            var result = await _doctor_Service.Get_All_For_Admin_Async(@params);
            return Ok(result);
        }

        /// <summary>Creates a new doctor account (full Vet record + Identity user + working hours).</summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Doctor_Create_Dto dto)
        {
            var result = await _doctor_Service.Create_Async(dto);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return StatusCode(201, result.Data);
        }

        /// <summary>Updates an existing doctor's profile and working hours.</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] Doctor_Update_Dto dto)
        {
            var result = await _doctor_Service.Update_Async(id, dto);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>Soft-deletes a doctor (sets Is_Deleted = true).</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _doctor_Service.Delete_Async(id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Doctor deleted successfully." });
        }
    }
}
