namespace ReceptionManagementAPI.DTO
{
    public class DriverCreateDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? ContactNo { get; set; }
        public int? CreatedBy { get; set; }
    }
}
