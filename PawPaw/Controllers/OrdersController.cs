using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers
{
    [Route("api/orders")]
    [Authorize]
    public class OrdersController : PawPaw_Api_Controller
    {
        private readonly IOrder_Service _order_Service;

        public OrdersController(IOrder_Service order_Service)
        {
            _order_Service = order_Service;
        }

        /// <summary>Checkout: converts the user's basket into N order rows then clears the basket.</summary>
        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var result = await _order_Service.Checkout_Async(current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return StatusCode(201, result.Data);
        }

        /// <summary>Returns the current user's order history (newest first).</summary>
        [HttpGet]
        public async Task<IActionResult> Get_My_Orders()
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var result = await _order_Service.Get_My_Orders_Async(current_User_Id);
            return Ok(result.Data);
        }

        /// <summary>Returns a single order owned by the current user.</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get_By_Id(int id)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var result = await _order_Service.Get_By_Id_Async(id, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}
