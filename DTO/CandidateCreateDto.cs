namespace ReceptionManagementAPI.DTO
{
    public class CandidateCreateDto
    {
        public string Name { get; set; }
        public string Location { get; set; }
        public string ContactNumber { get; set; }
        public int HrId { get; set; }
        public string HrECode { get; set; }
        public string HrName { get; set; }
        public int? EmployeeAtReception { get; set; }
        public string PurposeOfVisit { get; set; }

    }
}
