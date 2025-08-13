using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Models;
using ReceptionManagementAPI.Request;

namespace ReceptionManagementAPI.Interfaces
{
    public interface IEmployeeService
    {
        //Task<List<EmployeeDto>> GetEmployeesWithSearchAsync(EmployeeSearchRequest request);

        Task<List<sp_GetEmployeesWithSearchAndPagingResult>> GetEmployeesWithSearchAsync(EmployeeSearchRequest request);
    }
}
