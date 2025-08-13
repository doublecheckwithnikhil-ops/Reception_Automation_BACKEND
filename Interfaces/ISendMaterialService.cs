using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Interfaces
{
    public interface ISendMaterialService
    {
        Task<ApiResponse> AddSendMaterialAsync(SendMaterialPostDto dto);

        Task<ApiResponseWithData<List<SendMaterialGetDto>>> GetAllSendMaterialsAsync();

        Task<ApiResponse> UpdateSendMaterialDetailsAsync(SendMaterialUpdateDto dto);

        Task<ApiResponse> SoftDeleteSendMaterialAsync(long id, int deletedBy);

    }
}
