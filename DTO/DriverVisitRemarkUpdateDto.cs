namespace ReceptionManagementAPI.DTO
{
    public class DriverVisitRemarkUpdateDto
    {
        public int DriverId { get; set; }
        public string? TimeSlot { get; set; } // Example: "EightToNine", "NineToTen" etc.
        public DateTime? VisitDate { get; set; }
        public string? Remark { get; set; }
        public int? EmployeeAtReception { get; set; }
        //public int? UpdatedBy { get; set; }
    }
}
