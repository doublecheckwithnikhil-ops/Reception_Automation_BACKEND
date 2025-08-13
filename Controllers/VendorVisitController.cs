using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Implementation;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorVisitController : ControllerBase
    {
        private readonly IVendorVisitService _service;

        public VendorVisitController(IVendorVisitService service)
        {
            _service = service;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddVendorVisit([FromBody] VendorVisitPostDto dto)
        {
            var result = await _service.AddVendorVisitAsync(dto);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllVendorVisits()
        {
            var result = await _service.GetAllVendorVisitsAsync();
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateVendorVisit([FromBody] VendorVisitUpdateDto dto)
        {
            if (dto == null || dto.Id <= 0)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Invalid data. VendorVisit ID is required."
                });
            }

            var response = await _service.UpdateVendorVisitAsync(dto);

            if (response.Success)
                return Ok(response);
            else
                return StatusCode(500, response); // Or use BadRequest(response) if it's a user error
        }

        [HttpPost("update-outtime")]
        public async Task<IActionResult> UpdateOutTime([FromBody] VendorOutTimeDto dto)
        {
            if (dto == null || dto.Id <= 0)
                return BadRequest("Invalid request");

            var result = await _service.UpdateOutTimeAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> SoftDeleteVendorVisit(long id, [FromQuery] int deletedBy)
        {
            var result = await _service.SoftDeleteVendorVisitAsync(id, deletedBy);

            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }

        //[HttpOptions]
        //public IActionResult Options()
        //{
        //    return Ok();
        //}
    }
}
