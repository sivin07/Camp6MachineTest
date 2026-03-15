
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Repositories;
using WebApplication1.Services;

namespace WebApplication1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<AssestDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AssetManagementConnection")));


            // Asset module
            builder.Services.AddScoped<Iassetrepository, AssetRepositoryImpl>();
            builder.Services.AddScoped<IAssetService, AssetServiceImpl>();

            // Vendor module
            builder.Services.AddScoped<IVendorRepository, VendorRepositoryImpl>();
            builder.Services.AddScoped<IVendorService, VendorServiceImpl>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
