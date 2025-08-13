using Microsoft.EntityFrameworkCore;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Models;

namespace ReceptionManagementAPI.Implementation
{
    public class DivisionService : IDivisionService
    {
        private readonly ReceptionManagementContext _context;

        public DivisionService(ReceptionManagementContext context)
        {
            _context = context;
        }

        public async Task<List<DivisionDto>> GetAllActiveDivisionsAsync()
        {
            return await _context.DivisionMasters
                .Where(d => d.IsActive == true && d.IsDeleted == false)
                .Select(d => new DivisionDto
                {
                    Id = d.Id,
                    Division = d.Division
                })
                .ToListAsync();
        }
    }
}
