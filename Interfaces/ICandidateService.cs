using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Models;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Interfaces
{
    public interface ICandidateService
    {
        Task<ApiResponse> AddCandidateAsync(CandidateCreateDto dto);
        Task<ApiResponseWithData<List<CandidateGetDto>>> GetAllCandidatesAsync();
        Task<Candidate> GetCandidateByIdAsync(int id);
        Task<bool> DeleteCandidateAsync(int id);
        Task<ApiResponse> UpdateOutTimeAsync(CandidateOutTimeDto dto);
        Task<ApiResponse> UpdateCandidateAsync(CandidateUpdateDto dto);
        Task<ApiResponse> SoftDeleteCandidateVisitAsync(int id, int deletedBy);
    }
}
