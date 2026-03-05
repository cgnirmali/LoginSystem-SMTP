using LoginSystem.Interfaces;
using LoginSystem.Repositories;
using LoginSystem.Services;
using LoginSystem;
using Microsoft.EntityFrameworkCore;

namespace LoginSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? "Server=(localdb)\\mssqllocaldb;Database=LoginSystem;Trusted_Connection=True;";
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddTransient<IEmailService, EmailService>();
            builder.Services.AddTransient<IOtpRepository, OtpRepository>();
            builder.Services.AddTransient<IOtpService, OtpService>();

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
