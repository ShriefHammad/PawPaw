using Core.Dtos.Marketplace;
using Core.Interfaces;
using Core.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers
{
    [Route("api/products")]
    [Authorize]
    public class ProductsController : PawPaw_Api_Controller
    {
        private readonly IProduct_Service _product_Service;
        private readonly IFile_Service _file_Service;

        private const string Product_Pic_Folder = "products";

        public ProductsController(IProduct_Service product_Service, IFile_Service file_Service)
        {
            _product_Service = product_Service;
            _file_Service = file_Service;
        }

        /// <summary>
        /// Returns paginated products. Filter by ?category_id=, ?animal_type_id=, ?search=
        /// Sort with ?sort=name_asc|name_desc|price_asc|price_desc.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Get_All([FromQuery] Product_Params @params)
        {
            var result = await _product_Service.Get_All_Async(@params);
            return Ok(result.Data);
        }

        /// <summary>Returns a single product with seller, animal type, and category info.</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get_By_Id(int id)
        {
            var result = await _product_Service.Get_By_Id_Async(id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>Creates a product. Accepts multipart/form-data with optional Pic file.</summary>
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create(
            [FromForm] int animal_type_id,
            [FromForm] string name,
            [FromForm] decimal price,
            [FromForm] string? description,
            IFormFile? pic)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var dto = new Product_Create_Dto
            {
                Animal_Type_Id = animal_type_id,
                Name = name,
                Description = description,
                Price = price
            };

            if (pic is { Length: > 0 })
            {
                using var stream = pic.OpenReadStream();
                dto.Pic_Url = await _file_Service.Save_Async(stream, pic.FileName, Product_Pic_Folder);
            }

            var result = await _product_Service.Create_Async(dto, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return StatusCode(201, result.Data);
        }

        /// <summary>Updates the caller's own product. Pic is optional — omit to keep existing.</summary>
        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] int animal_type_id,
            [FromForm] string name,
            [FromForm] decimal price,
            [FromForm] string? description,
            IFormFile? pic)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var dto = new Product_Update_Dto
            {
                Animal_Type_Id = animal_type_id,
                Name = name,
                Description = description,
                Price = price
            };

            if (pic is { Length: > 0 })
            {
                using var stream = pic.OpenReadStream();
                dto.Pic_Url = await _file_Service.Save_Async(stream, pic.FileName, Product_Pic_Folder);
            }

            var result = await _product_Service.Update_Async(id, dto, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>Soft-deletes the caller's own product.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var current_User_Id = Get_Current_User_Id();
            if (current_User_Id is null)
                return Unauthorized();

            var result = await _product_Service.Delete_Async(id, current_User_Id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Product deleted successfully." });
        }
    }
}
