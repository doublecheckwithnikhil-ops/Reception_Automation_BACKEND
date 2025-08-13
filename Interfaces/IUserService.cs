using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponseWithData<LoginResponseDto>> LoginAsync(LoginRequestDto request);
    }
}
