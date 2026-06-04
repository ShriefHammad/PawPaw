using Core.Dtos.AI;
using Core.Interfaces;
using Core.Result;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PawPaw.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AIController : ControllerBase
    {
        private readonly IAIService _aiService;

        public AIController(IAIService aiService)
        {
            _aiService = aiService;
        }

        [HttpPost("pet-advice")]
        public async Task<IActionResult> GetPetAdvice([FromForm] string? text, IFormFile? photo)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentUserId is null)
                return Unauthorized();

            Service_Result<PetAdviceResponseDto> result;

            // Route to the correct endpoint
            if (photo != null)
                result = await _aiService.GetImageAdviceAsync(text, photo);
            else if (!string.IsNullOrWhiteSpace(text))
                result = await _aiService.GetTextAdviceAsync(text);
            else
                return BadRequest(new { errors = new[] { "Please provide either text or a photo." } });

            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}