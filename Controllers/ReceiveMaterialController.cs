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
    public class ReceiveMaterialController : ControllerBase
    {
        private readonly IReceiveMaterialService _receiveMaterialService;

        public ReceiveMaterialController(IReceiveMaterialService sendMaterialService)
        {
            _receiveMaterialService = sendMaterialService;
        }


        [HttpPost("add")]
        public async Task<IActionResult> AddReceiveMaterial([FromBody] ReceiveMaterialPostDto dto)
        {
            var result = await _receiveMaterialService.AddReceiveMaterialAsync(dto);

            if (result.Success)
                return Ok(new { message = result.Message });

            return BadRequest(new { message = result.Message });

            //return StatusCode(500, new { error = result.Error, message = result.Message });
        }

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAllReceiveMaterials()
        {
            var result = await _receiveMaterialService.GetAllReceiveMaterialsAsync();

            if (result.Success)
                return Ok(new { data = result.Data, message = result.Message });

            return StatusCode(500, new {data = result.Data, message = result.Message });
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateReceiveMaterial([FromBody] ReceiveMaterialUpdateDto dto)
        {
            if (dto == null || dto.Id <= 0)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Invalid data. Receive Material ID is required."
                });
            }

            var response = await _receiveMaterialService.UpdateReceiveMaterialDetailsAsync(dto);

            if (response.Success)
                return Ok(response);
            else
                return StatusCode(500, response);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> SoftDeleteReceiveMaterial(long id, [FromQuery] int deletedBy)
        {
            var result = await _receiveMaterialService.SoftDeleteReceiveMaterialAsync(id, deletedBy);

            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }

    }
}
