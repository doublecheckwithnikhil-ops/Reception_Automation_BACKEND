using Microsoft.EntityFrameworkCore;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Models;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Implementation
{
    public class VendorService : IVendorService
    {
        private readonly ReceptionManagementContext _context;

    public VendorService(ReceptionManagementContext context)
    {
        _context = context;
    }

        public async Task<ApiResponseWithData<List<VendorGetDto>>> GetAllVendorsAsync()
        {
            var response = new ApiResponseWithData<List<VendorGetDto>>();

            try
            {
                var vendors = await _context.Vendors
                    .Where(c => c.IsActive && !c.IsDeleted)
                    .Select(v => new VendorGetDto
                    {
                        Id = (int)v.Id,
                        VendorName = v.VendorName,
                        VendorAddress = v.VendorAddress,
                        VendorContactNumber = v.VendorContactNumber
                    })
                    .ToListAsync();

                response.Success = true;
                response.Data = vendors;
                response.Message = "Vendors retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Failed to retrieve vendors. Error: {ex.Message}";
                response.Data = new List<VendorGetDto>();
            }

            return response;
        }

        public async Task<VendorGetDto> GetVendorByIdAsync(int id)
        {
            var vendor = await _context.Vendors.FindAsync(id);
            if (vendor == null) return null;

            return new VendorGetDto
            {
                Id = (int)vendor.Id,
                VendorName = vendor.VendorName,
                VendorAddress = vendor.VendorAddress,
                VendorContactNumber = vendor.VendorContactNumber
            };
        }

        public async Task<ApiResponse> AddVendorAsync(VendorPostDto dto)
        {
            try
            {
                var vendor = new Vendor
                {
                    VendorName = dto.VendorName,
                    VendorAddress = dto.VendorAddress,
                    VendorContactNumber = dto.VendorContactNumber,
                    CreatedBy = dto.CreatedBy,
                    CreatedOn = DateTime.Now,
                    IsActive = true,
                    IsDeleted = false
                };

                _context.Vendors.Add(vendor);
                await _context.SaveChangesAsync();

                return new ApiResponse { Success = true, Message = "Vendor added successfully." };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Message = $"Failed to add vendor. Error: {ex.Message}" };
            }
        }

        public async Task<ApiResponse> UpdateVendorAsync(VendorUpdateDto dto)
        {
            var response = new ApiResponse();

            try
            {
                var vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.Id == dto.Id);

                if (vendor == null)
                {
                    response.Success = false;
                    response.Message = "Vendor not found.";
                    return response;
                }

                // Update fields

                vendor.VendorName = dto.VendorName;
                vendor.VendorAddress = dto.VendorAddress;
                vendor.VendorContactNumber = dto.VendorContactNumber;
                vendor.UpdatedBy = dto.UpdatedBy;
                vendor.UpdatedOn = DateTime.Now;

                _context.Vendors.Update(vendor);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Vendor updated successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Failed to update Vendor. Error: {ex.Message}";
            }

            return response;
        }
        public async Task<ApiResponse> SoftDeleteVendorAsync(long id, int deletedBy)
        {
            var response = new ApiResponse();
            try
            {
                var entity = await _context.Vendors.FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = $"Vendor with Id {id} not found.";
                    return response;
                }

                if (entity.IsDeleted)
                {
                    response.Success = false;
                    response.Message = $"Vendor with Id {id} is already deleted.";
                    return response;
                }

                entity.IsDeleted = true;
                entity.IsActive = false;
                entity.DeletedBy = deletedBy;
                entity.DeletedOn = DateTime.Now;

                _context.Vendors.Update(entity);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Vendor entry deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "An error occurred while deleting Vendor entry. Error : " + ex.Message;
            }

            return response;
        }


    }
}
