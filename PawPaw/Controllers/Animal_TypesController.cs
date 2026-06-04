using Core.Interfaces;
using Core.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PawPaw.Controllers
{
    [Route("api/animal-types")]
    [Authorize]
    public class Animal_TypesController : PawPaw_Api_Controller
    {
        private readonly IAnimal_Type_Service _animal_Type_Service;

        public Animal_TypesController(IAnimal_Type_Service animal_Type_Service)
        {
            _animal_Type_Service = animal_Type_Service;
        }

        /// <summary>Returns animal types, optionally filtered by ?category_id=X.</summary>
        [HttpGet]
        public async Task<IActionResult> Get_All([FromQuery] Animal_Type_Params @params)
        {
            var result = await _animal_Type_Service.Get_All_Async(@params);
            return Ok(result.Data);
        }

        /// <summary>Returns a single animal type by id.</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get_By_Id(int id)
        {
            var result = await _animal_Type_Service.Get_By_Id_Async(id);
            if (!result.Is_Success)
                return StatusCode(result.Status_Code, new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}
