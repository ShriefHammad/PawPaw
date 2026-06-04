using Core.Dtos.Admin;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers.Admin
{
    [Route("api/admin/categories")]
    [Authorize(Roles = "Admin")]
    public class Admin_CategoriesController : PawPaw_Api_Controller
    {
        private readonly IAdmin_Category_Service _admin_Category_Service;
        private readonly IFile_Service _file_Service;

        private const string Category_Pic_Folder = "categories";

        public Admin_CategoriesController(
            IAdmin_Category_Service admin_Category_Service,
            IFile_Service file_Service)
        {
            _admin_Category_Service = admin_Category_Service;
            _file_Service = file_Service;
        }

        /// <summary>Returns all categories. Use ?include_deleted=true to include soft-deleted.</summary>
        [HttpGet]
        public async Task<IActionResult> Get_All([FromQuery] bool include_deleted = false)
        {
            var result = await _admin_Category_Service.Get_All_Async(include_deleted);
            return Ok(result.Data);
        }

        /// <summary>Creates a new category. Accepts multipart/form-data with optional Pic file.</summary>
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create(
            [FromForm] string name,
            [FromForm] string? description,
            IFormFile? pic)
        {
            var dto = new Category_Create_Dto
            {
                Name = name,
                Description = description
            };

            if (pic is { Length: > 0 })
            {
                using var stream = pic.OpenReadStream();
                dto.Pic_Url = await _file_Service.Save_Async(stream, pic.FileName, Category_Pic_Folder);
            }

            var result = await _admin_Category_Service.Create_Async(dto);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return StatusCode(201, result.Data);
        }

        /// <summary>Updates a category. Pic is optional — omit to keep existing image.</summary>
        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] string name,
            [FromForm] string? description,
            IFormFile? pic)
        {
            var dto = new Category_Update_Dto
            {
                Name = name,
                Description = description
            };

            if (pic is { Length: > 0 })
            {
                using var stream = pic.OpenReadStream();
                dto.Pic_Url = await _file_Service.Save_Async(stream, pic.FileName, Category_Pic_Folder);
            }

            var result = await _admin_Category_Service.Update_Async(id, dto);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }

        /// <summary>Soft-deletes a category.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _admin_Category_Service.Delete_Async(id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(new { message = "Category deleted successfully." });
        }
    }
}
