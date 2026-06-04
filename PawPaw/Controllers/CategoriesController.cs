using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers
{
    [Route("api/categories")]
    [Authorize]
    public class CategoriesController : PawPaw_Api_Controller
    {
        private readonly ICategory_Service _category_Service;

        public CategoriesController(ICategory_Service category_Service)
        {
            _category_Service = category_Service;
        }

        /// <summary>Returns all categories (medicine, food, toys, etc.).</summary>
        [HttpGet]
        public async Task<IActionResult> Get_All()
        {
            var result = await _category_Service.Get_All_Async();
            return Ok(result.Data);
        }

        /// <summary>Returns a single category by id.</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get_By_Id(int id)
        {
            var result = await _category_Service.Get_By_Id_Async(id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}
