namespace ReceptionManagementAPI.DTO
{
    public class VendorVisitUpdateDto
    {
        public long Id { get; set; }
        public bool? IsAppointment { get; set; }
        public string? VendorName { get; set; }
        public string? VendorRepresentativeName { get; set; }
        public string? VendorAddress { get; set; }
        public string? VendorContactNo { get; set; }
        public int? DivisionId { get; set; }
        public int? EmployeeAtReception { get; set; }
        public string? ConcernedPersonName { get; set; }
        public long? ConcernedPersonId { get; set; }
        public string? ConcernedPersonEcode { get; set; }
        public string? PurposeOfVisit { get; set; }
        //public DateTime? InDate { get; set; }
        //public TimeOnly? InTime { get; set; }
        public TimeOnly? OutTime { get; set; }
        public string? Remarks { get; set; }
        public string? Status { get; set; }
        public string? OfficeLocation { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
