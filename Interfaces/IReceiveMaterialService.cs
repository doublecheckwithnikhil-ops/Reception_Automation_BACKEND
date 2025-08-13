using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Interfaces
{
    public interface IReceiveMaterialService
    {
        Task<ApiResponse> AddReceiveMaterialAsync(ReceiveMaterialPostDto dto);

        Task<ApiResponseWithData<List<ReceiveMaterialGetDto>>> GetAllReceiveMaterialsAsync();

        Task<ApiResponse> UpdateReceiveMaterialDetailsAsync(ReceiveMaterialUpdateDto dto);

        Task<ApiResponse> SoftDeleteReceiveMaterialAsync(long id, int deletedBy);
    }
}
