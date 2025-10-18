using Microsoft.EntityFrameworkCore;
using VNEShop.Models;

namespace VNEShop
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Host=localhost;Database=ShopDb;Username=shop_user;Password=Qwerty123;";

            builder.Services.AddDbContext<ProductsContext>(option => option.UseNpgsql(connectionString));

            builder.Services.AddCors(option =>
            {
                option.AddPolicy("AllowFrontend", policy =>
                    policy.WithOrigins("http://localhost:7000") // указать домен
                        .AllowAnyHeader().AllowAnyMethod());
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowFrontend");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
