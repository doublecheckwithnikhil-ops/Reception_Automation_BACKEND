using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Interfaces
{
    public interface IDriverService
    {
        Task<ApiResponse> AddDriverAsync(DriverCreateDto dto);

        Task<ApiResponseWithData<List<DriverListDto>>> GetAllActiveDriversAsync();

        Task<ApiResponseWithData<DriverDetailsDto>> GetDriverByIdAsync(int id);

        Task<ApiResponse> UpdateDriverAsync(DriverUpdateDto dto);

        Task<ApiResponse> SoftDeleteDriverAsync(DriverDeleteDto dto);
    }
}
