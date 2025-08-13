using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Request;

namespace ReceptionManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost("GetAll")]
        //[HttpGet("GetAll")]
        public async Task<IActionResult> GetEmployees([FromBody] EmployeeSearchRequest request)
        {
            try
            {
                var employees = await _employeeService.GetEmployeesWithSearchAsync(request);
                return Ok(new { Success = true, Data = employees });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }
    }
}
