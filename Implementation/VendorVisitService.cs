using Microsoft.EntityFrameworkCore;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Models;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Implementation
{
    public class VendorVisitService : IVendorVisitService
    {
        private readonly ReceptionManagementContext _context;

        public VendorVisitService(ReceptionManagementContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse> AddVendorVisitAsync(VendorVisitPostDto dto)
        {
            var response = new ApiResponse();

            try
            {
                var visit = new VendorVisit
                {
                    IsAppointment = dto.IsAppointment,
                    VendorName = dto.VendorName,
                    VendorRepresentativeName = dto.VendorRepresentativeName,
                    VendorAddress = dto.VendorAddress,
                    VendorContactNo = dto.VendorContactNo,
                    DivisionId = dto.DivisionId,
                    EmployeeAtReception = dto.EmployeeAtReception,
                    ConcernedPersonName = dto.ConcernedPersonName,
                    ConcernedPersonId = dto.ConcernedPersonId,
                    ConcernedPersonEcode = dto.ConcernedPersonEcode,
                    PurposeOfVisit = dto.PurposeOfVisit,
                    InDate = DateTime.Now,
                    InTime = TimeOnly.FromDateTime(DateTime.Now),
                    CreatedOn = DateTime.Now,
                    CreatedBy = dto.EmployeeAtReception,
                    OfficeLocation = dto.OfficeLocation,
                    IsActive = true,
                    IsDeleted = false
                    //Status = "Pending"
    };

                _context.VendorVisits.Add(visit);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Vendor visit added successfully.";
            }
            catch (Exception ex)
            {
               
                response.Success = false;
                //response.Message = "Error while adding vendor visit.";
                response.Message = $"Failed to add Vendor visit. Error: {ex.Message}";
                //response.Error = ex.Message;
            }

            return response;
        }

        public async Task<ApiResponseWithData<List<VendorVisitGetDto>>> GetAllVendorVisitsAsync()
        {
            var response = new ApiResponseWithData<List<VendorVisitGetDto>>();

            try
            {
                var visits = await _context.VendorVisits
                    .Where(v => v.IsActive && !v.IsDeleted)
                    .Select(v => new VendorVisitGetDto
                    {
                        Id = v.Id,
                        IsAppointment = v.IsAppointment,
                        VendorName = v.VendorName,
                        VendorRepresentativeName = v.VendorRepresentativeName,
                        VendorAddress = v.VendorAddress,
                        VendorContactNo = v.VendorContactNo,
                        DivisionId = v.DivisionId,
                        Division = (v.DivisionId != null && v.DivisionId != 0) ? _context.DivisionMasters.FirstOrDefault(m => m.Id == v.DivisionId).Division ?? "" : "",
                        EmployeeAtReception = v.EmployeeAtReception,
                        ConcernedPersonName = v.ConcernedPersonName,
                        ConcernedPersonId = v.ConcernedPersonId,
                        ConcernedPersonEcode = v.ConcernedPersonEcode,
                        PurposeOfVisit = v.PurposeOfVisit,
                        InDate = v.InDate,
                        InTime = v.InTime.HasValue ? v.InTime.Value.ToTimeSpan() : TimeSpan.Zero,
                        //OutTime = v.OutTime.HasValue ? v.OutTime.Value.ToTimeSpan() : TimeSpan.Zero,
                        OutTime = v.OutTime.HasValue ? v.OutTime.Value.ToTimeSpan() : null,
                        Status = v.Status,
                        Remarks = v.Remarks,
                        EmpAtRecpName = _context.UserMasters.FirstOrDefault(m => m.Id == v.CreatedBy).Name,
                        EmpAtRecpECode = _context.UserMasters.FirstOrDefault(m => m.Id == v.CreatedBy).ECode,
                        OfficeLocation = v.OfficeLocation,
                        CreatedBy = v.CreatedBy,
                        CreatedOn = v.CreatedOn,
                        UpdatedBy = v.UpdatedBy,
                        UpdatedOn = v.UpdatedOn
                    })
                    .OrderByDescending(v => v.Id)
                    .ToListAsync();

                response.Success = true;
                response.Message = "Vendor visits fetched successfully.";
                response.Data = visits;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"An error occurred while fetching Vendor visits: {ex.Message}";
                //response.Error = ex.Message;
            }

            return response;
        }

        public async Task<ApiResponse> UpdateVendorVisitAsync(VendorVisitUpdateDto dto)
        {
            var response = new ApiResponse();

            try
            {
                var visit = await _context.VendorVisits.FirstOrDefaultAsync(v => v.Id == dto.Id);

                if (visit == null)
                {
                    response.Success = false;
                    response.Message = "Vendor visit not found.";
                    return response;
                }

                // Update fields
                visit.IsAppointment = dto.IsAppointment;
                visit.VendorName = dto.VendorName;
                visit.VendorRepresentativeName = dto.VendorRepresentativeName;
                visit.VendorAddress = dto.VendorAddress;
                visit.VendorContactNo = dto.VendorContactNo;
                visit.DivisionId = dto.DivisionId;
                visit.EmployeeAtReception = dto.EmployeeAtReception;
                visit.ConcernedPersonName = dto.ConcernedPersonName;
                visit.ConcernedPersonId = dto.ConcernedPersonId;
                visit.ConcernedPersonEcode = dto.ConcernedPersonEcode;
                visit.PurposeOfVisit = dto.PurposeOfVisit;
                visit.OfficeLocation = dto.OfficeLocation;
                //visit.InDate = dto.InDate;
                //visit.InTime = dto.InTime;
                visit.OutTime = dto.OutTime;
                visit.Remarks = dto.Remarks;
                visit.Status = dto.Status;
                visit.UpdatedOn = DateTime.Now;
                //visit.UpdatedBy = dto.EmployeeAtReception;
                visit.UpdatedBy = dto.UpdatedBy;


                _context.VendorVisits.Update(visit);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Vendor visit updated successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Failed to update Vendor visit. Error: {ex.Message}";
            }

            return response;
        }

        public async Task<ApiResponse> UpdateOutTimeAsync(VendorOutTimeDto dto)
        {
            var response = new ApiResponse();

            try
            {
                var visit = await _context.VendorVisits.FindAsync(dto.Id);

                if (visit == null)
                {
                    response.Success = false;
                    response.Message = "Vendor visit not found.";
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

        public async Task<ApiResponse> SoftDeleteVendorVisitAsync(long id, int deletedBy)
        {
            var response = new ApiResponse();
            try
            {
                var entity = await _context.VendorVisits.FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = $"Vendor visit with Id {id} not found.";
                    return response;
                }

                if (entity.IsDeleted)
                {
                    response.Success = false;
                    response.Message = $"Vendor visit with Id {id} is already deleted.";
                    return response;
                }

                entity.IsDeleted = true;
                entity.IsActive = false;
                entity.DeletedBy = deletedBy;
                entity.DeletedOn = DateTime.Now;

                _context.VendorVisits.Update(entity);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Vendor visit entry deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "An error occurred while deleting Vendor visit entry. Error : " + ex.Message;
            }

            return response;
        }

    }
}
