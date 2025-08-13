namespace ReceptionManagementAPI.DTO
{
    public class VendorVisitPostDto
    {
        public bool? IsAppointment { get; set; }
        public string VendorName { get; set; }
        public string VendorRepresentativeName { get; set; }
        public string VendorAddress { get; set; }
        public string VendorContactNo { get; set; }
        public int? DivisionId { get; set; }
        public int? EmployeeAtReception { get; set; }
        public string ConcernedPersonName { get; set; }
        public long? ConcernedPersonId { get; set; }
        public string ConcernedPersonEcode { get; set; }
        public string PurposeOfVisit { get; set; }
        public string? OfficeLocation { get; set; }
    }
}
