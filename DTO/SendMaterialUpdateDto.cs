namespace ReceptionManagementAPI.DTO
{
    public class SendMaterialUpdateDto
    {
        public long Id { get; set; }
        public string? Type { get; set; }   // drop down
        public string? SenderName { get; set; }  // employee dropdown
        public long? SenderId { get; set; }
        public string? SenderCode { get; set; }
        public string? ReceiverAddress { get; set; }  //employee / vendor dropdown
        public string? ReceiverContactNo { get; set; }
        public string? ReceiverName { get; set; }
        public string? ReceiverCode { get; set; }
        public long? ReceiverId { get; set; }
        //public int? EmployeeAtReception { get; set; }  // have to see 
        public int? DivisionId { get; set; }
        //public string? Division { get; set; }     // not required
        public string? SendThrough { get; set; }  // drop down
        public string? ConsignmentNo { get; set; }
        public decimal? MaterialWeight { get; set; }
        public int? MaterialCount { get; set; }
        public string? ContainerType { get; set; }  // drop down
        public string? CourierPersonDetails { get; set; }
        public string? VehicleDetails { get; set; }
        public string? GatePassNumber { get; set; }
        public string? MaterialDescription { get; set; }
        public string? BillOrChallanNumber { get; set; }
        public DateTime? OutDate { get; set; }  //will see this  
        public TimeOnly? OutTime { get; set; }  //will see this
        public string? CourierCompany { get; set; } // drop down
        public int? UpdatedBy { get; set; }
        public string? Status { get; set; }
        public string? Remarks { get; set; }
        public decimal? Amount { get; set; }
    }
}
