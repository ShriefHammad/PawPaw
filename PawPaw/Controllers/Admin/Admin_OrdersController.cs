using Core.Dtos.Admin;
using Core.Interfaces;
using Core.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers.Admin
{
    [Route("api/admin/orders")]
    [Authorize(Roles = "Admin")]
    public class Admin_OrdersController : PawPaw_Api_Controller
    {
        private readonly IAdmin_Order_Service _admin_Order_Service;

        public Admin_OrdersController(IAdmin_Order_Service admin_Order_Service)
        {
            _admin_Order_Service = admin_Order_Service;
        }

        /// <summary>Returns all orders system-wide. Filters: ?user_id=, ?status=Pending|Confirmed|...</summary>
        [HttpGet]
        public async Task<IActionResult> Get_All([FromQuery] Admin_Order_Params @params)
        {
            var result = await _admin_Order_Service.Get_All_Async(@params);
            return Ok(result);
        }

        /// <summary>Returns a single order with buyer info.</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get_By_Id(int id)
        {
            var result = await _admin_Order_Service.Get_By_Id_Async(id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>
        /// Updates an order's status. Allowed transitions:
        /// Pending -> Confirmed/Cancelled, Confirmed -> Shipped/Cancelled,
        /// Shipped -> Delivered/Cancelled. Delivered/Cancelled are terminal.
        /// </summary>
        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> Update_Status(int id, [FromBody] Admin_Order_Status_Update_Dto dto)
        {
            var result = await _admin_Order_Service.Update_Status_Async(id, dto);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}
