using BLL.Services.Auth;
using Core.Dtos.Auth;
using Core.Result;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuth_Service _auth_Service;

        public AuthController(IAuth_Service auth_Service)
        {
            _auth_Service = auth_Service;
        }

        [HttpPost("register/pet-owner")]
        [ProducesResponseType(typeof(Auth_Response_Dto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Register_Pet_Owner([FromBody] Register_Pet_Owner_Dto dto)
        {
            var result = await _auth_Service.Register_Pet_Owner_Async(dto);
            return Build_Response(result);
        }

        [HttpPost("register/doctor")]
        [ProducesResponseType(typeof(Auth_Response_Dto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Register_Doctor([FromBody] Register_Doctor_Dto dto)
        {
            var result = await _auth_Service.Register_Doctor_Async(dto);
            return Build_Response(result);
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(Auth_Response_Dto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] Login_Dto dto)
        {
            var result = await _auth_Service.Login_Async(dto);
            return Build_Response(result);
        }

        private IActionResult Build_Response<T>(Service_Result<T> result)
        {
            if (result.Is_Success)
                return StatusCode(result.Status_Code, result.Data);

            return StatusCode(result.Status_Code, new { Errors = result.Errors });
        }
    }
}
