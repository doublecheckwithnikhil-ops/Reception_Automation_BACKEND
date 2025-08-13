using ReceptionManagementAPI.DTO;

namespace ReceptionManagementAPI.Interfaces
{
    public interface IDivisionService
    {
        Task<List<DivisionDto>> GetAllActiveDivisionsAsync();
    }
}
