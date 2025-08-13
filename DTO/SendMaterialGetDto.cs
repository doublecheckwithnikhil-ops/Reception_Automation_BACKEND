namespace ReceptionManagementAPI.DTO
{
    public class SendMaterialGetDto
    {
        public long Id { get; set; }
        public string? Type { get; set; }
        public string? SenderName { get; set; }
        public long? SenderId { get; set; }
        public string? SenderCode { get; set; }
        public string? ReceiverAddress { get; set; }
        public string? ReceiverContactNo { get; set; }
        public string? ReceiverName { get; set; }
        public string? ReceiverCode { get; set; }
        public long? ReceiverId { get; set; }
        public int? EmployeeAtReception { get; set; }
        public int? DivisionId { get; set; }
        public string? Division { get; set; }
        public string? SendThrough { get; set; }
        public string? ConsignmentNo { get; set; }
        public decimal? MaterialWeight { get; set; }
        public int? MaterialCount { get; set; }
        public string? ContainerType { get; set; }
        public string? CourierPersonDetails { get; set; }
        public string? VehicleDetails { get; set; }
        public string? GatePassNumber { get; set; }
        public string? MaterialDescription { get; set; }
        public string? BillOrChallanNumber { get; set; }
        public DateTime? OutDate { get; set; }
        public TimeSpan? OutTime { get; set; }
        public string? EmpAtRecpName { get; set; }
        public string? EmpAtRecpECode { get; set; }
        public string? CourierCompany { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? Status { get; set; }
        public string? Remarks { get; set; }

        public decimal? Amount { get; set; }
    }
}
