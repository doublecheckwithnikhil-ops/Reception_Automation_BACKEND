using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Interfaces
{
    public interface IVendorService
    {
        Task<ApiResponseWithData<List<VendorGetDto>>> GetAllVendorsAsync();
        Task<VendorGetDto> GetVendorByIdAsync(int id);
        Task<ApiResponse> AddVendorAsync(VendorPostDto dto);
        //Task UpdateVendorAsync(int id, VendorPostDto dto);
        //Task DeleteVendorAsync(int id);
        Task<ApiResponse> UpdateVendorAsync(VendorUpdateDto dto);
        Task<ApiResponse> SoftDeleteVendorAsync(long id, int deletedBy);
    }
}
