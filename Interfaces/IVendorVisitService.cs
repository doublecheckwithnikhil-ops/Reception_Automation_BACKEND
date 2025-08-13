using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Interfaces
{
    public interface IVendorVisitService
    {
        Task<ApiResponse> AddVendorVisitAsync(VendorVisitPostDto dto);

        Task<ApiResponseWithData<List<VendorVisitGetDto>>> GetAllVendorVisitsAsync();

        Task<ApiResponse> UpdateVendorVisitAsync(VendorVisitUpdateDto dto);

        Task<ApiResponse> UpdateOutTimeAsync(VendorOutTimeDto dto);

        Task<ApiResponse> SoftDeleteVendorVisitAsync(long id, int deletedBy);
    }
}
