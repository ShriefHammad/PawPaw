using Core.Interfaces;
using Core.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers.Admin
{
    [Route("api/admin/products")]
    [Authorize(Roles = "Admin")]
    public class Admin_ProductsController : PawPaw_Api_Controller
    {
        private readonly IProduct_Service _product_Service;

        public Admin_ProductsController(IProduct_Service product_Service)
        {
            _product_Service = product_Service;
        }

        /// <summary>
        /// Returns all products (paginated).
        /// Filters: ?category_id=, ?animal_type_id=, ?seller_id=, ?search=, ?include_deleted=true
        /// Sort: ?sort=name_asc|name_desc|price_asc|price_desc
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Get_All([FromQuery] Admin_Product_Params @params)
        {
            var result = await _product_Service.Get_All_For_Admin_Async(@params);
            return Ok(result);
        }

        /// <summary>Soft-deletes any product regardless of ownership.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _product_Service.Delete_As_Admin_Async(id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Product deleted successfully." });
        }
    }
}
