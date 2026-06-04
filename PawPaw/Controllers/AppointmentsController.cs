using Core.Dtos.Appointments;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PawPaw.Controllers
{
    [Route("api/appointments")]
    [Authorize]
    public class AppointmentsController : PawPaw_Api_Controller
    {
        private readonly IAppointment_Service _appointment_Service;

        public AppointmentsController(IAppointment_Service appointment_Service)
        {
            _appointment_Service = appointment_Service;
        }

        [HttpGet("me")]
        public async Task<IActionResult> Get_My_Appointments()
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId is null)
                return Unauthorized();

            var result = await _appointment_Service.Get_My_AppointmentsAsync(currentUserId);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        [HttpGet("vet/{vetId}")]//get appointments for te vet
        public async Task<IActionResult> Get_Appointments_For_Vet(string vetId)
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId is null)
                return Unauthorized();

            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            var result = await _appointment_Service.Get_Appointments_For_VetAsync(vetId, currentUserId, role);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Create_Appointment_Dto dto)
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId is null)
                return Unauthorized();

            var result = await _appointment_Service.Create_Async(dto, currentUserId);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return StatusCode(201, result.Data);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> Update_Status(int id, [FromBody] Update_Appointment_Status_Dto dto)
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId is null)
                return Unauthorized();

            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            var result = await _appointment_Service.Update_Status_Async(id, dto, currentUserId, role);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Cancel(int id)
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId is null)
                return Unauthorized();

            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            var result = await _appointment_Service.Cancel_Async(id, currentUserId, role);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Appointment cancelled successfully." });
        }
        /// <summary>
        /// Get list of unique patients for the logged-in doctor.
        /// </summary>
        [HttpGet("me/patients")]
        public async Task<IActionResult> Get_My_Patients()
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId is null)
                return Unauthorized();

            var result = await _appointment_Service.Get_My_PatientsAsync(currentUserId);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}