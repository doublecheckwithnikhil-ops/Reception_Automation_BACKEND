using Microsoft.EntityFrameworkCore;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Models;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Implementation
{
    public class DriverVisitService : IDriverVisitService
    {
        private readonly ReceptionManagementContext _context;

        public DriverVisitService(ReceptionManagementContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse> AddDriverVisitAsync(DriverVisitCreateDto dto)
        {
            try
            {
                var today = DateTime.Now.Date;

                // Check if record already exists for the driver for today
                bool exists = await _context.DriverVisits
                    .AnyAsync(v => v.DriverId == dto.DriverId
                                && v.VisitDate.HasValue
                                && v.VisitDate.Value.Date == today
                                && !v.IsDeleted);

                if (exists)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "A visit record for this driver already exists today."
                    };
                }

                var driverVisit = new DriverVisit
                {
                    EightToNineRemark = dto.EightToNineRemark,
                    NineToTenRemark = dto.NineToTenRemark,
                    TenToElevenRemark = dto.TenToElevenRemark,
                    ElevenToTwelveRemark = dto.ElevenToTwelveRemark,
                    TwelveToOneRemark = dto.TwelveToOneRemark,
                    OneToTwoRemark = dto.OneToTwoRemark,
                    TwoToThreeRemark = dto.TwoToThreeRemark,
                    ThreeToFourRemark = dto.ThreeToFourRemark,
                    FourToFiveRemark = dto.FourToFiveRemark,
                    DriverId = dto.DriverId,
                    EmployeeAtReception = dto.EmployeeAtReception,
                    VisitDate = DateTime.Now,
                    CreatedBy = dto.EmployeeAtReception,
                    CreatedOn = DateTime.Now,
                    IsActive = true,
                    IsDeleted = false
                };

                _context.DriverVisits.Add(driverVisit);
                await _context.SaveChangesAsync();

                return new ApiResponse
                {
                    Success = true,
                    Message = "Driver visit details added successfully."
                };
            }
            catch (Exception)
            {
                // Ideally log the exception
                return new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while adding driver visit details."
                };
            }
        }

        public async Task<ApiResponseWithData<List<DriverVisitDto>>> GetAllDriverVisitsAsync()
        {
            try
            {
                var visits = await _context.DriverVisits
                                .Where(v => v.IsActive && !v.IsDeleted)
                                .Select(dv => new DriverVisitDto
                                    {
                                        Id = dv.Id,
                                        EightToNineRemark = dv.EightToNineRemark,
                                        NineToTenRemark = dv.NineToTenRemark,
                                        TenToElevenRemark = dv.TenToElevenRemark,
                                        ElevenToTwelveRemark = dv.ElevenToTwelveRemark,
                                        TwelveToOneRemark = dv.TwelveToOneRemark,
                                        OneToTwoRemark = dv.OneToTwoRemark,
                                        TwoToThreeRemark = dv.TwoToThreeRemark,
                                        ThreeToFourRemark = dv.ThreeToFourRemark,
                                        FourToFiveRemark = dv.FourToFiveRemark,
                                        DriverId = dv.DriverId,
                                        EmployeeAtReception = dv.EmployeeAtReception,
                                        EmpAtRecepName = _context.UserMasters.FirstOrDefault(m => m.Id == dv.CreatedBy).Name,
                                        EmpAtRecepCode = _context.UserMasters.FirstOrDefault(m => m.Id == dv.CreatedBy).ECode,
                                        VisitDate = dv.VisitDate,
                                        CreatedBy = dv.CreatedBy,
                                        CreatedOn = dv.CreatedOn
                                    }).ToListAsync();

                return new ApiResponseWithData<List<DriverVisitDto>>
                {
                    Success = true,
                    Message = "Driver visits fetched successfully.",
                    Data = visits
                };
            }
            catch (Exception)
            {
                return new ApiResponseWithData<List<DriverVisitDto>>
                {
                    Success = false,
                    Message = "An error occurred while fetching driver visits.",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse> AddOrUpdateDriverVisitRemarkAsync(DriverVisitRemarkUpdateDto request)
        {
            try
            {
                //var visit = await _context.DriverVisits
                //    .FirstOrDefaultAsync(x => x.DriverId == request.DriverId && x.VisitDate == request.VisitDate && x.IsActive && !x.IsDeleted);

                var visit = await _context.DriverVisits
                    .FirstOrDefaultAsync(x => x.DriverId == request.DriverId && EF.Functions.DateDiffDay(x.VisitDate, request.VisitDate) == 0 && x.IsActive && !x.IsDeleted);

                if (visit == null)
                {
                    // Create new record
                    visit = new DriverVisit
                    {
                        DriverId = request.DriverId,
                        VisitDate = request.VisitDate,
                        EmployeeAtReception = request.EmployeeAtReception,
                        CreatedBy = request.EmployeeAtReception,
                        CreatedOn = DateTime.Now
                    };

                    SetRemarkForTimeSlot(visit, request.TimeSlot, request.Remark);

                    _context.DriverVisits.Add(visit);
                }
                else
                {
                    // Update existing record
                    SetRemarkForTimeSlot(visit, request.TimeSlot, request.Remark);

                    //visit.EmployeeAtReception = request.EmployeeAtReception;
                    visit.UpdatedBy = request.EmployeeAtReception;
                    visit.UpdatedOn = DateTime.Now;

                    _context.DriverVisits.Update(visit);
                }

                await _context.SaveChangesAsync();

                return new ApiResponse
                {
                    Success = true,
                    Message = "Driver visit remark saved successfully."
                };
            }
            catch (Exception)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while saving driver visit remark."
                };
            }
        }

        private void SetRemarkForTimeSlot(DriverVisit visit, string? timeSlot, string? remark)
        {
            switch (timeSlot)
            {
                case "EightToNine":
                    visit.EightToNineRemark = remark;
                    break;
                case "NineToTen":
                    visit.NineToTenRemark = remark;
                    break;
                case "TenToEleven":
                    visit.TenToElevenRemark = remark;
                    break;
                case "ElevenToTwelve":
                    visit.ElevenToTwelveRemark = remark;
                    break;
                case "TwelveToOne":
                    visit.TwelveToOneRemark = remark;
                    break;
                case "OneToTwo":
                    visit.OneToTwoRemark = remark;
                    break;
                case "TwoToThree":
                    visit.TwoToThreeRemark = remark;
                    break;
                case "ThreeToFour":
                    visit.ThreeToFourRemark = remark;
                    break;
                case "FourToFive":
                    visit.FourToFiveRemark = remark;
                    break;
                default:
                    throw new ArgumentException("Invalid time slot.");
            }
        }

        public async Task<ApiResponse> UpdateDriverVisitAsync(DriverVisitUpdateDto request)
        {
            var response = new ApiResponse();

            try
            {
                var visit = await _context.DriverVisits
                    .FirstOrDefaultAsync(x => x.Id == request.Id && x.IsActive && !x.IsDeleted);

                if (visit == null)
                {
                    response.Success = false;
                    response.Message = "Driver visit not found.";
                    return response;
                }

                // Update fields
                visit.EightToNineRemark = request.EightToNineRemark;
                visit.NineToTenRemark = request.NineToTenRemark;
                visit.TenToElevenRemark = request.TenToElevenRemark;
                visit.ElevenToTwelveRemark = request.ElevenToTwelveRemark;
                visit.TwelveToOneRemark = request.TwelveToOneRemark;
                visit.OneToTwoRemark = request.OneToTwoRemark;
                visit.TwoToThreeRemark = request.TwoToThreeRemark;
                visit.ThreeToFourRemark = request.ThreeToFourRemark;
                visit.FourToFiveRemark = request.FourToFiveRemark;
                //visit.EmployeeAtReception = request.EmployeeAtReception;
                visit.UpdatedBy = request.UpdatedBy;
                visit.UpdatedOn = DateTime.Now;

                _context.DriverVisits.Update(visit);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Driver visit updated successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"An error occurred while updating driver visit: {ex.Message}";
            }

            return response;
        }





    }
}
