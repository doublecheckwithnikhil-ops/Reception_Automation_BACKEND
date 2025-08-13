namespace ReceptionManagementAPI.DTO
{
    public class ReceiveMaterialUpdateDto
    {
        public long Id { get; set; }
        public string? Type { get; set; }   // drop down
        public string? SenderName { get; set; }     // vendor drop down // employee drop down
        public long? SenderId { get; set; }
        public string? SenderCode { get; set; }
        public string? SenderAddress { get; set; }
        public string? SenderContactNo { get; set; }
        public string? ReceiverName { get; set; }   // employee drop down
        public string? ReceiverCode { get; set; }
        public long? ReceiverId { get; set; }
        //public int? ReceivedBy { get; set; }  // have to see
        public int? DivisionId { get; set; }
        //public string? Division { get; set; }  // not required
        public string? ReceiveThrough { get; set; } // drop down
        public string? ConsignmentNo { get; set; }
        public decimal? MaterialWeight { get; set; }
        public int? MaterialCount { get; set; }
        public string? ContainerType { get; set; }  // drop down
        public string? CourierPersonDetails { get; set; }
        public string? VehicleDetails { get; set; }
        public string? GatePassNumber { get; set; }
        public string? MaterialDescription { get; set; }
        public string? BillOrChallanNumber { get; set; }
        public string? PickedByName { get; set; }   // drop down
        public string? PickedByCode { get; set; }
        public long? PickedById { get; set; }
        //public int? EmployeeAtReception { get; set; }  // have to see
        public string? CourierCompany { get; set; }
        public DateTime? InDate { get; set; }
        public TimeOnly? InTime { get; set; }
        //public string? EmpAtRecpName { get; set; }    // not required
        //public string? EmpAtRecpECode { get; set; }   // not required
        //public int? CreatedBy { get; set; }   // not required
        //public DateTime? CreatedOn { get; set; }  // not required
        public int? UpdatedBy { get; set; }
        //public DateTime? UpdatedOn { get; set; }  // not required
        public string? Status { get; set; }
        public string? Remarks { get; set; }
        public decimal? Amount { get; set; }
    }
}
