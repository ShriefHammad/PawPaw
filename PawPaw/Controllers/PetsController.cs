using Core.Dtos.Pets;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PetsController : PawPaw_Api_Controller
    {
        private readonly IPetService _petService;

        public PetsController(IPetService petService)
        {
            _petService = petService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Create_Pet_Dto dto)
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId == null)
                return Unauthorized();

            var result = await _petService.Create_Async(dto, currentUserId);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return StatusCode(201, result.Data);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyPets()
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId == null)
                return Unauthorized();

            var result = await _petService.Get_My_PetsAsync(currentUserId);
            return Ok(result.Data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId == null)
                return Unauthorized();

            var result = await _petService.Get_By_Id_Async(id, currentUserId);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Update_Pet_Dto dto)
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId == null)
                return Unauthorized();

            var result = await _petService.Update_Async(id, dto, currentUserId);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var currentUserId = Get_Current_User_Id();
            if (currentUserId == null)
                return Unauthorized();

            var result = await _petService.Delete_Async(id, currentUserId);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Pet deleted successfully." });
        }
    }
}