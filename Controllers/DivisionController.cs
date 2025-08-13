using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;

namespace ReceptionManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DivisionController : ControllerBase
    {
        private readonly IDivisionService _divisionService;

        public DivisionController(IDivisionService divisionService)
        {
            _divisionService = divisionService;
        }

        [HttpGet("active")]
        public async Task<ActionResult<List<DivisionDto>>> GetActiveDivisions()
        {
            var divisions = await _divisionService.GetAllActiveDivisionsAsync();
            return Ok(divisions);
        }
    }
}
