using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Interfaces
{
    public interface IDriverVisitService
    {
        Task<ApiResponse> AddDriverVisitAsync(DriverVisitCreateDto dto);

        Task<ApiResponseWithData<List<DriverVisitDto>>> GetAllDriverVisitsAsync();

        Task<ApiResponse> AddOrUpdateDriverVisitRemarkAsync(DriverVisitRemarkUpdateDto request);

        Task<ApiResponse> UpdateDriverVisitAsync(DriverVisitUpdateDto request);



    }
}
