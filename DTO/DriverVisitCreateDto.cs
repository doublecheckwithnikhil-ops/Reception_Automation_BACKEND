namespace ReceptionManagementAPI.DTO
{
    public class DriverVisitCreateDto
    {
        public string? EightToNineRemark { get; set; }
        public string? NineToTenRemark { get; set; }
        public string? TenToElevenRemark { get; set; }
        public string? ElevenToTwelveRemark { get; set; }
        public string? TwelveToOneRemark { get; set; }
        public string? OneToTwoRemark { get; set; }
        public string? TwoToThreeRemark { get; set; }
        public string? ThreeToFourRemark { get; set; }
        public string? FourToFiveRemark { get; set; }
        public int DriverId { get; set; }
        public int? EmployeeAtReception { get; set; }
        //public int CreatedBy { get; set; } // taking from frontend as well


    }
}
