using Core.Interfaces;
using Core.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace PawPaw.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DoctorsController : PawPaw_Api_Controller   // changed base class
    {
        private readonly IDoctorService _doctor_Service;

        public DoctorsController(IDoctorService doctor_Service)
        {
            _doctor_Service = doctor_Service;
        }

        [HttpGet]
        public async Task<IActionResult> Get_All([FromQuery] Doctor_Params doctorParams)
        {
            var result = await _doctor_Service.Get_All_Async(doctorParams);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get_By_Id(string id)
        {
            var result = await _doctor_Service.Get_By_Id_Async(id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        [HttpGet("me")]
        public async Task<IActionResult> Get_My_Profile()
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId is null)
                return Unauthorized();

            var result = await _doctor_Service.Get_My_ProfileAsync(currentUserId);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}