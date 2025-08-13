namespace ReceptionManagementAPI.DTO
{
    public class VendorVisitGetDto
    {
        public long Id { get; set; }
        public bool? IsAppointment { get; set; }
        public string VendorName { get; set; }
        public string VendorRepresentativeName { get; set; }
        public string VendorAddress { get; set; }
        public string VendorContactNo { get; set; }
        public int? DivisionId { get; set; }
        public string? Division { get; set; }
        public int? EmployeeAtReception { get; set; }
        public string ConcernedPersonName { get; set; }
        public long? ConcernedPersonId { get; set; }
        public string ConcernedPersonEcode { get; set; }
        public string PurposeOfVisit { get; set; }
        public DateTime? InDate { get; set; }
        public TimeSpan? InTime { get; set; }
        public TimeSpan? OutTime { get; set; }
        public string? Status { get; set; }
        public string? Remarks { get; set; }
        public string? EmpAtRecpName { get; set; }
        public string? EmpAtRecpECode { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? OfficeLocation { get; set; }
    }
}
