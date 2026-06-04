using Core.Dtos.Marketplace;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers
{
    [Route("api/basket")]
    [Authorize]
    public class BasketController : PawPaw_Api_Controller
    {
        private readonly IBasket_Service _basket_Service;

        public BasketController(IBasket_Service basket_Service)
        {
            _basket_Service = basket_Service;
        }

        /// <summary>Returns the current user's basket with items, totals, and prices.</summary>
        [HttpGet]
        public async Task<IActionResult> Get_My_Basket()
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var result = await _basket_Service.Get_My_Basket_Async(current_User_Id);
            return Ok(result.Data);
        }

        /// <summary>Adds a product to the basket. If item already exists, quantity is incremented.</summary>
        [HttpPost]
        public async Task<IActionResult> Add_Item([FromBody] Basket_Add_Item_Dto dto)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var result = await _basket_Service.Add_Item_Async(current_User_Id, dto);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>Sets the quantity of an existing basket item to an exact value.</summary>
        [HttpPut("{productId:int}")]
        public async Task<IActionResult> Update_Item(int productId, [FromBody] Basket_Update_Item_Dto dto)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var result = await _basket_Service.Update_Item_Async(current_User_Id, productId, dto);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>Removes a single item from the basket.</summary>
        [HttpDelete("{productId:int}")]
        public async Task<IActionResult> Remove_Item(int productId)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var result = await _basket_Service.Remove_Item_Async(current_User_Id, productId);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>Clears the entire basket.</summary>
        [HttpDelete]
        public async Task<IActionResult> Clear()
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var result = await _basket_Service.Clear_Async(current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Basket cleared." });
        }
    }
}
