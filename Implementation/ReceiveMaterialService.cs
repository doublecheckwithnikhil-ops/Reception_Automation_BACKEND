using Microsoft.EntityFrameworkCore;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Models;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Implementation
{
    public class ReceiveMaterialService : IReceiveMaterialService
    {
        private readonly ReceptionManagementContext _context;

        public ReceiveMaterialService(ReceptionManagementContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse> AddReceiveMaterialAsync(ReceiveMaterialPostDto dto)
        {
            var response = new ApiResponse();

            try
            {
                var receiveMaterial = new ReceiveMaterial
                {
                    Type = dto.Type,
                    SenderName = dto.SenderName,
                    SenderId = dto.SenderId ?? 0,
                    SenderCode = dto.SenderCode,
                    SenderAddress = dto.SenderAddress,
                    SenderContactNo = dto.SenderContactNo,
                    ReceiverName = dto.ReceiverName,
                    ReceiverCode = dto.ReceiverCode,
                    ReceiverId = dto.ReceiverId ?? 0,
                    DivisionId = dto.DivisionId ?? 0,
                    ReceiveThrough = dto.ReceiveThrough,
                    ConsignmentNo = dto.ConsignmentNo,
                    MaterialWeight = dto.MaterialWeight ?? 0,
                    MaterialCount = dto.MaterialCount ?? 0,
                    ContainerType = dto.ContainerType,
                    CourierPersonDetails = dto.CourierPersonDetails,
                    VehicleDetails = dto.VehicleDetails,
                    GatePassNumber = dto.GatePassNumber,
                    MaterialDescription = dto.MaterialDescription,
                    BillOrChallanNumber = dto.BillOrChallanNumber,
                    PickedByName = dto.PickedByName,
                    PickedByCode = dto.PickedByCode,
                    PickedById = dto.PickedById ?? 0,
                    ReceivedBy = dto.EmployeeAtReception ?? 0, //  currently employee at reception is receiving the Courier
                    EmployeeAtReception = dto.EmployeeAtReception ?? 0,
                    CourierCompany = dto.CourierCompany,
                    InDate = dto.InDate ?? DateTime.Now,
                    InTime = TimeOnly.FromDateTime(DateTime.Now),
                    CreatedBy = dto.EmployeeAtReception ?? 0, // You can change based on logged-in user
                    CreatedOn = DateTime.Now,
                    Status = "Received", // Default value if needed
                    Remarks = dto.Remarks,
                    Amount = dto.Amount,  // Default, can be calculated or updated later
                    IsActive = true,
                    IsDeleted = false
                };

                _context.ReceiveMaterials.Add(receiveMaterial);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Receive material added successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                //response.Message = "Error while adding receive material.";
                response.Message = $"Failed to add ReceiveMaterial. Error: {ex.Message}";
                //response.Error = ex.Message;
            }

            return response;
        }

        public async Task<ApiResponseWithData<List<ReceiveMaterialGetDto>>> GetAllReceiveMaterialsAsync()
        {
            var response = new ApiResponseWithData<List<ReceiveMaterialGetDto>>();

            try
            {
                var materials = await _context.ReceiveMaterials
                    .Where(r => r.IsActive && !r.IsDeleted)
                    //.OrderByDescending(r => r.CreatedOn) // <-- latest first
                    .OrderByDescending(r => r.Id)  // <--  latest first by id
                    .Select(r => new ReceiveMaterialGetDto
                    {
                        Id = r.Id,
                        Type = r.Type,
                        SenderName = r.SenderName,
                        SenderId = (long?)r.SenderId,
                        SenderCode = r.SenderCode,
                        SenderAddress = r.SenderAddress,
                        SenderContactNo = r.SenderContactNo,
                        ReceiverName = r.ReceiverName,
                        ReceiverCode = r.ReceiverCode,
                        ReceiverId = (long?)r.ReceiverId,
                        DivisionId = (int?)r.DivisionId,
                        Division = (r.DivisionId != null && r.DivisionId != 0) ? _context.DivisionMasters.FirstOrDefault(m => m.Id == r.DivisionId).Division ?? "" : "",
                        ReceiveThrough = r.ReceiveThrough,
                        ConsignmentNo = r.ConsignmentNo,
                        MaterialWeight = (decimal?)r.MaterialWeight,
                        MaterialCount = (int?)r.MaterialCount,
                        ContainerType = r.ContainerType,
                        CourierPersonDetails = r.CourierPersonDetails,
                        VehicleDetails = r.VehicleDetails,
                        GatePassNumber = r.GatePassNumber,
                        MaterialDescription = r.MaterialDescription,
                        BillOrChallanNumber = r.BillOrChallanNumber,
                        InDate = (DateTime?)r.InDate,
                        InTime = r.InTime.HasValue ? r.InTime.Value.ToTimeSpan() : TimeSpan.Zero,
                        EmpAtRecpName = _context.UserMasters.FirstOrDefault(m => m.Id == r.CreatedBy).Name,
                        EmpAtRecpECode = _context.UserMasters.FirstOrDefault(m => m.Id == r.CreatedBy).ECode,
                        ReceivedBy = (int?)r.ReceivedBy,
                        EmployeeAtReception = r.EmployeeAtReception,
                        PickedByName = r.PickedByName,
                        PickedByCode = r.PickedByCode,
                        PickedById = r.PickedById,
                        CourierCompany = r.CourierCompany,
                        CreatedBy = (int?)r.CreatedBy,
                        CreatedOn = (DateTime?)r.CreatedOn,
                        UpdatedBy = r.UpdatedBy,
                        UpdatedOn = r.UpdatedOn,
                        Status = r.Status,
                        Remarks = r.Remarks,
                        Amount = (decimal?)r.Amount
                    })
                    .ToListAsync();

                response.Success = true;
                response.Data = materials;
                response.Message = "Receive materials fetched successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"An error occurred while fetching data: {ex.Message}";
                response.Data = null;
            }

            return response;
        }

        public async Task<ApiResponse> UpdateReceiveMaterialDetailsAsync(ReceiveMaterialUpdateDto dto)
        {
            var response = new ApiResponse();

            try
            {
                var detail = await _context.ReceiveMaterials.FirstOrDefaultAsync(v => v.Id == dto.Id);

                if (detail == null)
                {
                    response.Success = false;
                    response.Message = "Receive Material detail not found.";
                    return response;
                }
                // Update fields
                detail.Type = dto.Type;
                detail.SenderName = dto.SenderName;
                detail.SenderId = dto.SenderId;
                detail.SenderCode = dto.SenderCode;
                detail.SenderAddress = dto.SenderAddress;
                detail.SenderContactNo = dto.SenderContactNo;
                detail.ReceiverName = dto.ReceiverName;
                detail.ReceiverCode = dto.ReceiverCode;
                detail.ReceiverId = dto.ReceiverId;
                detail.DivisionId = dto.DivisionId;
                detail.ReceiveThrough = dto.ReceiveThrough;
                detail.ConsignmentNo = dto.ConsignmentNo;
                detail.MaterialWeight = dto.MaterialWeight;
                detail.MaterialCount = dto.MaterialCount;
                detail.ContainerType = dto.ContainerType;
                detail.CourierPersonDetails = dto.CourierPersonDetails;
                detail.VehicleDetails = dto.VehicleDetails;
                detail.GatePassNumber = dto.GatePassNumber;
                detail.MaterialDescription = dto.MaterialDescription;
                detail.BillOrChallanNumber = dto.BillOrChallanNumber;
                detail.PickedByName = dto.PickedByName;
                detail.PickedByCode = dto.PickedByCode;
                detail.PickedById = dto.PickedById;
                detail.CourierCompany = dto.CourierCompany;
                detail.InDate = dto.InDate;
                detail.InTime = dto.InTime;
                detail.Status = dto.Status;
                detail.Remarks = dto.Remarks;
                detail.Amount = dto.Amount;
                detail.UpdatedBy = dto.UpdatedBy;
                detail.UpdatedOn = DateTime.Now;
               
                _context.ReceiveMaterials.Update(detail);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = " Receive material detail updated successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Failed to update Receive Material detail. Error: {ex.Message}";
            }
            return response;
        }

        public async Task<ApiResponse> SoftDeleteReceiveMaterialAsync(long id, int deletedBy)
        {
            var response = new ApiResponse();
            try
            {
                var entity = await _context.ReceiveMaterials.FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = $"Receive Material with Id {id} not found.";
                    return response;
                }

                if (entity.IsDeleted)
                {
                    response.Success = false;
                    response.Message = $"Receive Material with Id {id} is already deleted.";
                    return response;
                }

                entity.IsDeleted = true;
                entity.IsActive = false;
                entity.DeletedBy = deletedBy;
                entity.DeletedOn = DateTime.Now;

                _context.ReceiveMaterials.Update(entity);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Receive Material entry deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "An error occurred while deleting ReceiveMaterial. Error : " + ex.Message;
            }

            return response;
        }

    }
}
