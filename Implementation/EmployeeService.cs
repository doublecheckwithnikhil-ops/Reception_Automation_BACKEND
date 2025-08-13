using Microsoft.Data.SqlClient;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Models;
using ReceptionManagementAPI.Request;

namespace ReceptionManagementAPI.Implementation
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ReceptionManagementContext _context;

        public EmployeeService(ReceptionManagementContext context)
        {
            _context = context;
        }

        //public async Task<List<EmployeeDto>> GetEmployeesWithSearchAsync(EmployeeSearchRequest request)
        public async Task<List<sp_GetEmployeesWithSearchAndPagingResult>> GetEmployeesWithSearchAsync(EmployeeSearchRequest request)
        {
            try
            {
                var searchParam = new SqlParameter("@SearchTerm", string.IsNullOrWhiteSpace(request.SearchTerm) ? DBNull.Value : request.SearchTerm);
                var pageParam = new SqlParameter("@PageNumber", request.PageNumber);
                var sizeParam = new SqlParameter("@PageSize", request.PageSize);
                //
                // Save to database using stored procedure
                //int result = await _context.GetProcedures().sp_InsertCandidateDocsAsync(
                //    0, // No candidateId, using 0 or null as placeholder
                //    filePath,
                //    docType,
                //    file.Length.ToString(),
                //    "System");
                //
                int ra;
                //var result = await _context.GetProcedures().sp_GetEmployeesWithSearchAndPagingAsync(searchParam, pageParam, sizeParam,ra);
                var result = await _context.GetProcedures().sp_GetEmployeesWithSearchAndPagingAsync(request.SearchTerm, request.PageNumber, request.PageSize);

                // .FromSqlRaw("EXEC sp_GetEmployeesWithSearchAndPaging @SearchTerm, @PageNumber, @PageSize",
                //             searchParam, pageParam, sizeParam)
                // .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                // Log error here if needed
                throw new ApplicationException("Error fetching employees", ex);
            }
        }
    }
}
