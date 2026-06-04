using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PawPaw.Controllers
{
    [ApiController]
    public abstract class PawPaw_Api_Controller : ControllerBase
    {
        protected string? Get_Current_User_Id()
            => User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
