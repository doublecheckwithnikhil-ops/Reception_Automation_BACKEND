using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriverVisitController : ControllerBase
    {
        private readonly IDriverVisitService _driverVisitService;

        public DriverVisitController(IDriverVisitService driverVisitService)
        {
            _driverVisitService = driverVisitService;
        }

        //[HttpPost("AddDriverVisit")]
        [HttpPost]
        public async Task<IActionResult> AddDriverVisit([FromBody] DriverVisitCreateDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Invalid request data."
                });
            }

            var response = await _driverVisitService.AddDriverVisitAsync(dto);

            if (response.Success)
                return Ok(response);
            else
                return BadRequest(response);
        }

        [HttpGet("GetAllDriverVisits")]
        public async Task<IActionResult> GetAllDriverVisits()
        {
            var response = await _driverVisitService.GetAllDriverVisitsAsync();
            return Ok(response);
        }

        //[HttpPost("AddOrUpdateDriverVisitRemark")]
        [HttpPost("AddOrUpdateRemark")]
        public async Task<IActionResult> AddOrUpdateDriverVisitRemark([FromBody] DriverVisitRemarkUpdateDto request)
        {
            var response = await _driverVisitService.AddOrUpdateDriverVisitRemarkAsync(request);
            return Ok(response);
        }

        [HttpPost("UpdateDriverVisit")]
        public async Task<IActionResult> UpdateDriverVisit([FromBody] DriverVisitUpdateDto request)
        {
            var result = await _driverVisitService.UpdateDriverVisitAsync(request);
            return Ok(result);
        }




    }
}
