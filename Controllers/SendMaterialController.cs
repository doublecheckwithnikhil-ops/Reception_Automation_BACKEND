using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SendMaterialController : ControllerBase
    {
        private readonly ISendMaterialService _sendMaterialService;

        public SendMaterialController(ISendMaterialService sendMaterialService)
        {
            _sendMaterialService = sendMaterialService;
        }

        [HttpPost]
        //[Route("api/sendmaterial")]
        public async Task<IActionResult> Post([FromBody] SendMaterialPostDto dto)
        {
            var result = await _sendMaterialService.AddSendMaterialAsync(dto);

            if (result.Success)
                return Ok(new { message = result.Message });
            else
                return BadRequest(new { error = result.Message });
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _sendMaterialService.GetAllSendMaterialsAsync();

            if (result.Success)
            {
                return Ok(result); // 200 OK with data
            }
            else
            {
                return StatusCode(500, result); // 500 Internal Server Error with message
            }
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateSendMaterial([FromBody] SendMaterialUpdateDto dto)
        {
            if (dto == null || dto.Id <= 0)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Invalid data. Send Material ID is required."
                });
            }

            var response = await _sendMaterialService.UpdateSendMaterialDetailsAsync(dto);

            if (response.Success)
                return Ok(response);
            else
                return StatusCode(500, response);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> SoftDeleteSendMaterial(long id, [FromQuery] int deletedBy)
        {
            var result = await _sendMaterialService.SoftDeleteSendMaterialAsync(id, deletedBy);

            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }
    }
}
