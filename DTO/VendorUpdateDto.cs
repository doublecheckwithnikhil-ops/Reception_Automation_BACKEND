namespace ReceptionManagementAPI.DTO
{
    public class VendorUpdateDto
    {
        public int Id { get; set; }
        public string? VendorName { get; set; }
        public string? VendorAddress { get; set; }
        public string? VendorContactNumber { get; set; }
        public int UpdatedBy { get; set; }
    }
}
