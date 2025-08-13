using Microsoft.EntityFrameworkCore;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Models;
using ReceptionManagementAPI.Response;

namespace ReceptionManagementAPI.Implementation
{
    public class UserService : IUserService
    {
        private readonly ReceptionManagementContext _context;

        public UserService(ReceptionManagementContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseWithData<LoginResponseDto>> LoginAsync(LoginRequestDto request)
        {
            var response = new ApiResponseWithData<LoginResponseDto>();

            try
            {
                var user = await _context.UserMasters
                    .Where(u => !u.IsDeleted && u.IsActive &&
                                (u.ECode == request.Username || u.Email == request.Username) &&
                                u.Password == request.Password)
                    .Select(u => new LoginResponseDto
                    {
                        Id = u.Id,
                        Name = u.Name,
                        ECode = u.ECode,
                        Email = u.Email
                    })
                    .FirstOrDefaultAsync();

                //var user = await _context.UserMasters
                //    .Where(u => !u.IsDeleted && u.IsActive &&
                //                (u.ECode == request.Username || u.Email == request.Username) &&
                //                u.Password.Equals(request.Password, StringComparison.Ordinal))
                //    .Select(u => new LoginResponseDto
                //    {
                //        Id = u.Id,
                //        Name = u.Name,
                //        ECode = u.ECode,
                //        Email = u.Email
                //    })
                //    .FirstOrDefaultAsync();

                if (user != null)
                {
                    response.Success = true;
                    response.Message = "Login successful.";
                    response.Data = user;
                }
                else
                {
                    response.Success = false;
                    response.Message = "Invalid username or password.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"An error occurred during login: {ex.Message}";
            }

            return response;
        }
    }
}
