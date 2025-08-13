namespace ReceptionManagementAPI.DTO
{
    public class LoginRequestDto
    {
        public string Username { get; set; } // Can be ECode or Email
        public string Password { get; set; }
    }
}
