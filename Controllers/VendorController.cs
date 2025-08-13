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
    public class VendorController : ControllerBase
    {
        private readonly IVendorService _vendorService;

        public VendorController(IVendorService vendorService)
        {
            _vendorService = vendorService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var response = await _vendorService.GetAllVendorsAsync();

            if (response.Success)
                return Ok(response);

            return BadRequest(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VendorGetDto>> Get(int id)
        {
            var vendor = await _vendorService.GetVendorByIdAsync(id);
            if (vendor == null)
                return NotFound();

            return vendor;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] VendorPostDto dto)
        {
            var response = await _vendorService.AddVendorAsync(dto);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateVendor([FromBody] VendorUpdateDto dto)
        {
            if (dto == null || dto.Id <= 0)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Invalid data. Vendor entry ID is required."
                });
            }

            var response = await _vendorService.UpdateVendorAsync(dto);

            if (response.Success)
                return Ok(response);
            else
                return StatusCode(500, response);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> SoftDeleteVendor(int id, [FromQuery] int deletedBy)
        {
            var result = await _vendorService.SoftDeleteVendorAsync(id, deletedBy);

            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }
    }
}
