namespace ReceptionManagementAPI.DTO
{
    public class CandidateUpdateDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
        public string? ContactNumber { get; set; }
        public int? HrId { get; set; }
        public string? HrECode { get; set; }
        public string? HrName { get; set; }
        public int? EmployeeAtReception { get; set; }
        public string? PurposeOfVisit { get; set; }
        public TimeOnly? OutTime { get; set; }
        public string? Remarks { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
