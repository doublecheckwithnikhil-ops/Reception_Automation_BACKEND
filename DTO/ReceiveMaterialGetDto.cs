namespace ReceptionManagementAPI.DTO
{
    public class ReceiveMaterialGetDto
    {
        public long Id { get; set; }
        public string? Type { get; set; }
        public string? SenderName { get; set; }
        public long? SenderId { get; set; }
        public string? SenderCode { get; set; }
        public string? SenderAddress { get; set; }
        public string? SenderContactNo { get; set; }
        public string? ReceiverName { get; set; }
        public string? ReceiverCode { get; set; }
        public long? ReceiverId { get; set; }
        public int? ReceivedBy { get; set; }
        public int? DivisionId { get; set; }
        public string? Division { get; set; }
        public string? ReceiveThrough { get; set; }
        public string? ConsignmentNo { get; set; }
        public decimal? MaterialWeight { get; set; }
        public int? MaterialCount { get; set; }
        public string? ContainerType { get; set; }
        public string? CourierPersonDetails { get; set; }
        public string? VehicleDetails { get; set; }
        public string? GatePassNumber { get; set; }
        public string? MaterialDescription { get; set; }
        public string? BillOrChallanNumber { get; set; }
        public string? PickedByName { get; set; }
        public string? PickedByCode { get; set; }
        public long? PickedById { get; set; }
        public int? EmployeeAtReception { get; set; }
        public string? CourierCompany { get; set; }
        public DateTime? InDate { get; set; }
        public TimeSpan? InTime { get; set; }
        public string? EmpAtRecpName { get; set; }
        public string? EmpAtRecpECode { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? Status { get; set; }
        public string? Remarks { get; set; }
        public decimal? Amount { get; set; }
    }
}
