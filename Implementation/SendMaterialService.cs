using Microsoft.EntityFrameworkCore;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Models;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Implementation
{
    public class SendMaterialService : ISendMaterialService
    {
        private readonly ReceptionManagementContext _context;

        public SendMaterialService(ReceptionManagementContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse> AddSendMaterialAsync(SendMaterialPostDto dto)
        {
            try
            {
                var material = new SendMaterial
                {
                    Type = dto.Type,
                    SenderName = dto.SenderName,
                    SenderId = dto.SenderId,
                    SenderCode = dto.SenderCode,
                    ReceiverAddress = dto.ReceiverAddress,
                    ReceiverContactNo = dto.ReceiverContactNo,
                    ReceiverName = dto.ReceiverName,
                    ReceiverCode = dto.ReceiverCode,
                    ReceiverId = dto.ReceiverId,
                    EmployeeAtReception = dto.EmployeeAtReception ?? 0,
                    DivisionId = dto.DivisionId ?? 0,
                    SendThrough = dto.SendThrough,
                    ConsignmentNo = dto.ConsignmentNo,
                    MaterialWeight = dto.MaterialWeight ?? 0,
                    MaterialCount = dto.MaterialCount ?? 0,
                    ContainerType = dto.ContainerType,
                    CourierPersonDetails = dto.CourierPersonDetails,
                    VehicleDetails = dto.VehicleDetails,
                    GatePassNumber = dto.GatePassNumber,
                    MaterialDescription = dto.MaterialDescription,
                    BillOrChallanNumber = dto.BillOrChallanNumber,
                    CourierCompany = dto.CourierCompany,
                    OutDate = DateTime.Now,
                    OutTime = TimeOnly.FromDateTime(DateTime.Now),
                    CreatedBy = dto.EmployeeAtReception ?? 0, // Or set from logged-in user/session
                    CreatedOn = DateTime.Now,
                    Status = "Sent",
                    Remarks = dto.Remarks,
                    Amount = dto.Amount,
                    IsDeleted = false,
                    IsActive = true,
                };

                _context.SendMaterials.Add(material);
                await _context.SaveChangesAsync();

                return new ApiResponse
                {
                    Success = true,
                    Message = "SendMaterial record added successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = $"Failed to add SendMaterial. Error: {ex.Message}"
                };
            }
        }

        public async Task<ApiResponseWithData<List<SendMaterialGetDto>>> GetAllSendMaterialsAsync()
        {
            var response = new ApiResponseWithData<List<SendMaterialGetDto>>();

            try
            {
                var sendMaterials = await _context.SendMaterials
                    .Where(sm => sm.IsActive && !sm.IsDeleted)
                    //.OrderByDescending(r => r.CreatedOn) // <-- latest first
                    .OrderByDescending(r => r.Id)  // <--  latest first by id
                    .Select(sm => new SendMaterialGetDto
                    {
                        Id = sm.Id,
                        Type = sm.Type,
                        SenderName = sm.SenderName,
                        SenderId = sm.SenderId,
                        SenderCode = sm.SenderCode,
                        ReceiverAddress = sm.ReceiverAddress,
                        ReceiverContactNo = sm.ReceiverContactNo,
                        ReceiverName = sm.ReceiverName,
                        ReceiverCode = sm.ReceiverCode,
                        ReceiverId = sm.ReceiverId,
                        EmployeeAtReception = sm.EmployeeAtReception,
                        DivisionId = sm.DivisionId,
                        Division = (sm.DivisionId != null && sm.DivisionId != 0) ? _context.DivisionMasters.FirstOrDefault(m => m.Id == sm.DivisionId).Division ?? "": "",
                        SendThrough = sm.SendThrough,
                        ConsignmentNo = sm.ConsignmentNo,
                        MaterialWeight = (decimal?)sm.MaterialWeight,
                        MaterialCount = sm.MaterialCount,
                        ContainerType = sm.ContainerType,
                        CourierPersonDetails = sm.CourierPersonDetails,
                        VehicleDetails = sm.VehicleDetails,
                        GatePassNumber = sm.GatePassNumber,
                        MaterialDescription = sm.MaterialDescription,
                        BillOrChallanNumber = sm.BillOrChallanNumber,
                        CourierCompany = sm.CourierCompany,
                        OutDate = sm.OutDate,
                        OutTime = sm.OutTime.HasValue ? sm.OutTime.Value.ToTimeSpan() : TimeSpan.Zero,
                        EmpAtRecpName = _context.UserMasters.FirstOrDefault(m => m.Id == sm.CreatedBy).Name,
                        EmpAtRecpECode = _context.UserMasters.FirstOrDefault(m => m.Id == sm.CreatedBy).ECode,
                        CreatedBy = sm.CreatedBy,
                        CreatedOn = sm.CreatedOn,
                        UpdatedBy = sm.UpdatedBy,
                        UpdatedOn = sm.UpdatedOn,
                        Status = sm.Status,
                        Remarks = sm.Remarks,
                        Amount = (decimal?)sm.Amount
                    })
                    .ToListAsync();

                response.Success = true;
                response.Message = "Send material data fetched successfully.";
                response.Data = sendMaterials;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"An error occurred while fetching data: {ex.Message}";
                response.Data = null;
            }

            return response;
        }

        public async Task<ApiResponse> UpdateSendMaterialDetailsAsync(SendMaterialUpdateDto dto)
        {
            var response = new ApiResponse();

            try
            {
                var detail = await _context.SendMaterials.FirstOrDefaultAsync(v => v.Id == dto.Id);

                if (detail == null)
                {
                    response.Success = false;
                    response.Message = "Send Material detail not found.";
                    return response;
                }

                // Update fields
                detail.Type = dto.Type;
                detail.SenderName = dto.SenderName;
                detail.SenderId = dto.SenderId;
                detail.SenderCode = dto.SenderCode;
                detail.ReceiverAddress = dto.ReceiverAddress;
                detail.ReceiverContactNo = dto.ReceiverContactNo;
                detail.ReceiverName = dto.ReceiverName;
                detail.ReceiverCode = dto.ReceiverCode;
                detail.ReceiverId = dto.ReceiverId;
                //detail.EmployeeAtReception = dto.EmployeeAtReception;
                detail.DivisionId = dto.DivisionId;
                detail.SendThrough = dto.SendThrough;
                detail.ConsignmentNo = dto.ConsignmentNo;
                detail.MaterialWeight = dto.MaterialWeight;
                detail.MaterialCount = dto.MaterialCount;
                detail.ContainerType = dto.ContainerType;
                detail.CourierPersonDetails = dto.CourierPersonDetails;
                detail.VehicleDetails = dto.VehicleDetails;
                detail.GatePassNumber = dto.GatePassNumber;
                detail.MaterialDescription = dto.MaterialDescription;
                detail.BillOrChallanNumber = dto.BillOrChallanNumber;
                detail.CourierCompany = dto.CourierCompany;
                detail.Status = dto.Status;
                detail.Remarks = dto.Remarks;
                detail.Amount = dto.Amount;
                detail.UpdatedBy = dto.UpdatedBy;  // current user at reception
                detail.UpdatedOn = DateTime.Now;
                detail.OutDate = dto.OutDate;
                detail.OutTime = dto.OutTime;

                _context.SendMaterials.Update(detail);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = " Send material detail updated successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Failed to update Send Material detail. Error: {ex.Message}";
            }
            return response;
        }

        public async Task<ApiResponse> SoftDeleteSendMaterialAsync(long id, int deletedBy)
        {
            var response = new ApiResponse();
            try
            {
                var entity = await _context.SendMaterials.FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = $"SendMaterial with Id {id} not found.";
                    return response;
                }

                if (entity.IsDeleted)
                {
                    response.Success = false;
                    response.Message = $"SendMaterial with Id {id} is already deleted.";
                    return response;
                }

                entity.IsDeleted = true;
                entity.IsActive = false;
                entity.DeletedBy = deletedBy;
                entity.DeletedOn = DateTime.Now;

                _context.SendMaterials.Update(entity);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "SendMaterial entry deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "An error occurred while deleting SendMaterial. Error : "+ex.Message;
            }

            return response;
        }

    }
}
