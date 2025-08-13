
using Microsoft.EntityFrameworkCore;
using ReceptionManagementAPI.Implementation;
using ReceptionManagementAPI.Interfaces;
using ReceptionManagementAPI.Models;

namespace ReceptionManagementAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<ReceptionManagementContext>(options =>
                    options.UseSqlServer(builder.Configuration.GetConnectionString("ReceptionConnection")));
            builder.Services.AddControllers();
            builder.Services.AddScoped<ICandidateService, CandidateService>();
            builder.Services.AddScoped<IVendorService, VendorService>();
            builder.Services.AddScoped<IDivisionService, DivisionService>();
            builder.Services.AddScoped<ISendMaterialService, SendMaterialService>();
            builder.Services.AddScoped<IReceiveMaterialService, ReceiveMaterialService>();
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddScoped<IVendorVisitService, VendorVisitService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IDriverService, DriverService>();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Reception Management API",
                    Version = "v1",
                    Description = "API for managing Candidates and Vendors in the Reception system."
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            //{
            //    app.UseSwagger();
            //    app.UseSwaggerUI();
            //}

            // ✅ Always enable Swagger UI
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Reception Management API V1");
                c.RoutePrefix = "swagger"; // this ensures /swagger/index.html works
            });

              app.UseHttpsRedirection();
            //app.UseAuthorization();
            app.MapControllers();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseStaticFiles();
            //app.UseCors("Default");
            app.UseCors(builder => builder.WithOrigins("http://localhost:5174", "http://localhost:5161", "https://localhost:5161", "http://localhost:5173", "https://localhost:5173")
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader()
            );


            //app.UseEndpoints(endpoints =>
            //{
            //    endpoints.MapControllers();
            //});

            app.Run();
        }
    }
}
