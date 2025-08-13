namespace ReceptionManagementAPI.DTO
{
    public class CandidateGetDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string ContactNumber { get; set; }
        public int? HrId { get; set; }
        public string HrECode { get; set; }
        public string HrName { get; set; }
        public string PurposeOfVisit { get; set; }
        public DateTime? InDate { get; set; }
        public TimeSpan? InTime { get; set; }
        public TimeSpan? OutTime { get; set; }
        public string? Remarks { get; set; }
        public int? EmployeeAtReception { get; set; }
        public string? EmpAtRecpName { get; set; }
        public string? EmpAtRecpECode { get; set; }
        //public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
