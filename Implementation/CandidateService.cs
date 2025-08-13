using Microsoft.EntityFrameworkCore;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Models;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Implementation
{
    public class CandidateService : ICandidateService
    {
        private readonly ReceptionManagementContext _context;

        public CandidateService(ReceptionManagementContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse> AddCandidateAsync(CandidateCreateDto dto)
        {
            var response = new ApiResponse();
            try
            {
                var candidate = new Candidate
                {
                    Name = dto.Name,
                    Location = dto.Location,
                    ContactNumber = dto.ContactNumber,
                    HrId = dto.HrId,
                    HrECode = dto.HrECode,
                    HrName = dto.HrName,
                    PurposeOfVisit = dto.PurposeOfVisit,
                    InDate = DateTime.Now,
                    InTime = TimeOnly.FromDateTime(DateTime.Now),
                    CreatedOn = DateTime.Now,
                    CreatedBy = dto.EmployeeAtReception,
                    IsActive = true,
                    IsDeleted = false
                };

                    _context.Candidates.Add(candidate);
                    await _context.SaveChangesAsync();
                    response.Success = true;
                    response.Message = "Candidate visit added successfully.";
            }
            catch (Exception ex)
            {

                response.Success = false;
                //response.Message = "Error while adding vendor visit.";
                response.Message = $"Failed to add Candidate visit. Error: {ex.Message}";
                //response.Error = ex.Message;
            }
            return response;
        }

        public async Task<ApiResponseWithData<List<CandidateGetDto>>> GetAllCandidatesAsync()
        {
            var response = new ApiResponseWithData<List<CandidateGetDto>>();
            try
            {

                var visits = await _context.Candidates
                .Where(c => c.IsActive && !c.IsDeleted)
                .Select(c => new CandidateGetDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Location = c.Location,
                    ContactNumber = c.ContactNumber,
                    HrId = c.HrId,
                    HrECode = c.HrECode,
                    HrName = c.HrName,
                    PurposeOfVisit = c.PurposeOfVisit,
                    InDate = c.InDate,
                    InTime = c.InTime.HasValue ? c.InTime.Value.ToTimeSpan() : TimeSpan.Zero,
                    //OutTime = c.OutTime.HasValue ? c.OutTime.Value.ToTimeSpan() : TimeSpan.Zero,
                    OutTime = c.OutTime.HasValue ? c.OutTime.Value.ToTimeSpan() : null,
                    Remarks = c.Remarks,
                    EmployeeAtReception = c.CreatedBy,
                    EmpAtRecpName = _context.UserMasters.FirstOrDefault(m => m.Id == c.CreatedBy).Name,
                    EmpAtRecpECode = _context.UserMasters.FirstOrDefault(m => m.Id == c.CreatedBy).ECode,
                    //CreatedBy = c.CreatedBy,
                    CreatedOn = c.CreatedOn,
                    UpdatedBy = c.UpdatedBy,
                    UpdatedOn = c.UpdatedOn
                })
                .OrderByDescending(c => c.Id)
                .ToListAsync();

                response.Success = true;
                response.Message = "Candidate visits fetched successfully.";
                response.Data = visits;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"An error occurred while fetching Candidate visits: {ex.Message}";
                //response.Error = ex.Message;
            }

            return response;
        }

        public async Task<Candidate> GetCandidateByIdAsync(int id)
        {
            return await _context.Candidates.FindAsync(id);
        }
       
        public async Task<bool> DeleteCandidateAsync(int id)
        {
            var candidate = await _context.Candidates.FindAsync(id);
            if (candidate == null)
                return false;

            _context.Candidates.Remove(candidate);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ApiResponse> UpdateOutTimeAsync(CandidateOutTimeDto dto)
        {
            var response = new ApiResponse();

            try
            {
                var visit = await _context.Candidates.FindAsync(dto.Id);

                if (visit == null)
                {
                    response.Success = false;
                    response.Message = "Candidate visit not found.";
                    return response;
                }

                visit.OutTime = TimeOnly.FromDateTime(DateTime.Now);
                visit.UpdatedOn = DateTime.Now;

                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "OutTime updated successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Failed to update OutTime. Error: {ex.Message}";
            }

            return response;
        }

        public async Task<ApiResponse> UpdateCandidateAsync(CandidateUpdateDto dto)
        {
            var response = new ApiResponse();

            try
            {
                var visit = await _context.Candidates.FirstOrDefaultAsync(v => v.Id == dto.Id);

                if (visit == null)
                {
                    response.Success = false;
                    response.Message = "Candidate visit not found.";
                    return response;
                }

                // Update fields
                visit.Name = dto.Name;
                visit.Location = dto.Location;
                visit.ContactNumber = dto.ContactNumber;
                visit.HrId = dto.HrId;
                visit.HrECode = dto.HrECode;
                visit.HrName = dto.HrName;
                visit.CreatedBy = dto.EmployeeAtReception;
                visit.PurposeOfVisit = dto.PurposeOfVisit;
                visit.OutTime = dto.OutTime;
                visit.Remarks = dto.Remarks;
                visit.UpdatedBy = dto.UpdatedBy;
                visit.UpdatedOn = DateTime.Now;

                _context.Candidates.Update(visit);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Candidate visit updated successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Failed to update Candidate visit. Error: {ex.Message}";
            }

            return response;
        }

        public async Task<ApiResponse> SoftDeleteCandidateVisitAsync(int id, int deletedBy)
        {
            var response = new ApiResponse();
            try
            {
                var entity = await _context.Candidates.FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = $"Candidate visit with Id {id} not found.";
                    return response;
                }

                if (entity.IsDeleted)
                {
                    response.Success = false;
                    response.Message = $"Candidate visit with Id {id} is already deleted.";
                    return response;
                }

                entity.IsDeleted = true;
                entity.IsActive = false;
                entity.DeletedBy = deletedBy;
                entity.DeletedOn = DateTime.Now;

                _context.Candidates.Update(entity);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Candidate visit entry deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "An error occurred while deleting Candidate visit entry. Error : " + ex.Message;
            }

            return response;
        }



    }
}
