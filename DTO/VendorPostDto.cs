namespace ReceptionManagementAPI.DTO
{
    public class VendorPostDto
    {
        public string? VendorName { get; set; }
        public string? VendorAddress { get; set; }
        public string? VendorContactNumber { get; set; }
        public int CreatedBy { get; set; }
    }
}
