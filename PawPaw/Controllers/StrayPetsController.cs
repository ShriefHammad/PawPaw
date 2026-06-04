using BLL.Services.StrayPets;
using Core.Dtos.StrayPets;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PawPaw.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StrayPetsController : PawPaw_Api_Controller   // changed base class
    {
        private readonly IStrayPet_Service _strayPetService;

        public StrayPetsController(IStrayPet_Service strayPetService)
        {
            _strayPetService = strayPetService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] Create_StrayPet_Dto dto)
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId is null)
                return Unauthorized();

            var result = await _strayPetService.Create_Async(dto, currentUserId);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return StatusCode(201, result.Data);
        }

        [HttpGet("nearby")]
        public async Task<IActionResult> GetNearby(double lat, double lng, double radius = 10, string? status = null)
        {
            // No user ID needed for nearby list, but still requires login
            var currentUserId = Get_Current_User_Id();
            if (currentUserId is null)
                return Unauthorized();

            var result = await _strayPetService.Get_Nearby_Async(lat, lng, radius, status);
            return Ok(result.Data);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] Update_StrayPet_Status_Dto dto)
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId is null)
                return Unauthorized();

            var result = await _strayPetService.Update_Status_Async(id, dto, currentUserId);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}