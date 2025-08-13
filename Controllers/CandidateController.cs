using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Implementation;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Models;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateController : ControllerBase
    {
        private readonly ICandidateService _candidateService;

        public CandidateController(ICandidateService candidateService)
        {
            _candidateService = candidateService;
        }

        [HttpGet]
        public async Task<ActionResult> GetCandidates()
        {
            var result = await _candidateService.GetAllCandidatesAsync();
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> PostCandidate([FromBody] CandidateCreateDto dto)
        {
            var result = await _candidateService.AddCandidateAsync(dto);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Candidate>> GetById(int id)
        {
            var candidate = await _candidateService.GetCandidateByIdAsync(id);
            if (candidate == null)
                return NotFound();
            return candidate;
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateCandidateVisit([FromBody] CandidateUpdateDto dto)
        {
            if (dto == null || dto.Id <= 0)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Invalid data. Candidate Visit ID is required."
                });
            }

            var response = await _candidateService.UpdateCandidateAsync(dto);

            if (response.Success)
                return Ok(response);
            else
                return StatusCode(500, response); // Or use BadRequest(response) if it's a user error
        }

        [HttpPost("update-outtime")]
        public async Task<IActionResult> UpdateOutTime([FromBody] CandidateOutTimeDto dto)
        {
            if (dto == null || dto.Id <= 0)
                return BadRequest("Invalid request");

            var result = await _candidateService.UpdateOutTimeAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> SoftDeleteCandidateVisit(int id, [FromQuery] int deletedBy)
        {
            var result = await _candidateService.SoftDeleteCandidateVisitAsync(id, deletedBy);

            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }
    }
}

