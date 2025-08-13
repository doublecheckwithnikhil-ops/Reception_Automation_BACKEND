using Microsoft.EntityFrameworkCore;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Models;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Implementation
{
    public class DriverService  : IDriverService
    {
        private readonly ReceptionManagementContext _context;

        public DriverService(ReceptionManagementContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse> AddDriverAsync(DriverCreateDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Name))
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Driver name is required."
                    };

                var driver = new DriverMaster
                {
                    Name = dto.Name,
                    ContactNo = dto.ContactNo,
                    CreatedBy = dto.CreatedBy,
                    CreatedOn = DateTime.Now,
                    isActive = true,
                    isDeleted = false
                };

                _context.DriverMasters.Add(driver);
                await _context.SaveChangesAsync();

                return new ApiResponse
                {
                    Success = true,
                    Message = "Driver added successfully."
                };
            }
            catch (Exception ex)
            {
                // Log exception here if needed

                return new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while adding the driver."
                };
            }
        }

        public async Task<ApiResponseWithData<List<DriverListDto>>> GetAllActiveDriversAsync()
        {
            try
            {
                var drivers = await _context.DriverMasters
                    .Where(d => d.isActive && !d.isDeleted)
                    .Select(d => new DriverListDto
                    {
                        Id = d.Id,
                        Name = d.Name,
                        ContactNo = d.ContactNo
                    })
                    .ToListAsync();

                return new ApiResponseWithData<List<DriverListDto>>
                {
                    Success = true,
                    Message = "Active drivers fetched successfully.",
                    Data = drivers
                };
            }
            catch (Exception ex)
            {
                // Log exception here if needed

                return new ApiResponseWithData<List<DriverListDto>>
                {
                    Success = false,
                    Message = "An error occurred while fetching active drivers.",
                    Data = null
                };
            }
        }

        public async Task<ApiResponseWithData<DriverDetailsDto>> GetDriverByIdAsync(int id)
        {
            try
            {
                var driver = await _context.DriverMasters
                    .Where(d => d.Id == id && d.isActive && !d.isDeleted)
                    .Select(d => new DriverDetailsDto
                    {
                        Id = d.Id,
                        Name = d.Name,
                        ContactNo = d.ContactNo,
                        CreatedBy = d.CreatedBy,
                        EmployeeAtReception = _context.UserMasters.FirstOrDefault(m => m.Id == d.CreatedBy).Name,
                    })
                    .FirstOrDefaultAsync();

                if (driver == null)
                {
                    return new ApiResponseWithData<DriverDetailsDto>
                    {
                        Success = false,
                        Message = "Driver not found.",
                        Data = null
                    };
                }

                return new ApiResponseWithData<DriverDetailsDto>
                {
                    Success = true,
                    Message = "Driver details fetched successfully.",
                    Data = driver
                };
            }
            catch (Exception ex)
            {
                // Log exception here if needed

                return new ApiResponseWithData<DriverDetailsDto>
                {
                    Success = false,
                    Message = "An error occurred while fetching driver details.",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse> UpdateDriverAsync(DriverUpdateDto dto)
        {
            try
            {
                var driver = await _context.DriverMasters
                    .FirstOrDefaultAsync(d => d.Id == dto.Id && d.isActive && !d.isDeleted);

                if (driver == null)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Driver not found or inactive."
                    };
                }

                // Update only if values provided
                if (!string.IsNullOrWhiteSpace(dto.Name))
                    driver.Name = dto.Name;

                if (!string.IsNullOrWhiteSpace(dto.ContactNo))
                    driver.ContactNo = dto.ContactNo;

                driver.UpdatedBy = dto.UpdatedBy;
                driver.UpdatedOn = DateTime.Now;

                _context.DriverMasters.Update(driver);
                await _context.SaveChangesAsync();

                return new ApiResponse
                {
                    Success = true,
                    Message = "Driver details updated successfully."
                };
            }
            catch (Exception)
            {
                // Log exception here
                return new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while updating driver details."
                };
            }
        }

        public async Task<ApiResponse> SoftDeleteDriverAsync(DriverDeleteDto dto)
        {
            try
            {
                var driver = await _context.DriverMasters
                    .FirstOrDefaultAsync(d => d.Id == dto.Id && d.isActive && !d.isDeleted);

                if (driver == null)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Driver not found or already deleted."
                    };
                }

                driver.isActive = false;
                driver.isDeleted = true;
                driver.DeletedBy = dto.DeletedBy;
                driver.DeletedOn = DateTime.Now;

                _context.DriverMasters.Update(driver);
                await _context.SaveChangesAsync();

                return new ApiResponse
                {
                    Success = true,
                    Message = "Driver deleted successfully."
                };
            }
            catch (Exception)
            {
                // Log exception here
                return new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while deleting the driver."
                };
            }
        }
    }
}
