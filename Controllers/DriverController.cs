using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Implementation;
using ReceptionManagementAPI.Interfaces;

namespace ReceptionManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriverController : ControllerBase
    {
        private readonly IDriverService _driverService;

        public DriverController(DriverService driverService)
        {
            _driverService = driverService;
        }

        [HttpPost]
        public async Task<IActionResult> AddDriver([FromBody] DriverCreateDto dto)
        {
            var response = await _driverService.AddDriverAsync(dto);
            if (response.Success)
                return Ok(response);
            else
                return BadRequest(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllActiveDrivers()
        {
            var response = await _driverService.GetAllActiveDriversAsync();
            if (response.Success)
                return Ok(response);
            else
                return BadRequest(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDriverById(int id)
        {
            var response = await _driverService.GetDriverByIdAsync(id);
            if (response.Success)
                return Ok(response);
            else
                return NotFound(response);
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateDriver([FromBody] DriverUpdateDto dto)
        {
            var response = await _driverService.UpdateDriverAsync(dto);
            if (response.Success)
                return Ok(response);
            else
                return BadRequest(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDeleteDriver(int id, [FromQuery] int deletedBy)
        {
            var dto = new DriverDeleteDto
            {
                Id = id,
                DeletedBy = deletedBy
            };

            var response = await _driverService.SoftDeleteDriverAsync(dto);

            if (response.Success)
                return Ok(response);
            else
                return BadRequest(response);
        }
    }
}
