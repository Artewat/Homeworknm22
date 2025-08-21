using BankAPIMiddleware.Data;
using BankAPIMiddleware.Middleware;
using BankAPIMiddleware.Services;
using BankAPIMiddleware.Services.Implementations;

namespace BankAPIMiddleware
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddScoped<IClientService, ClientService>();
            builder.Services.AddScoped<IApiKeyService, ApiKeyService>();

            builder.Services.AddControllers();
            builder.Services.AddDbContext<ApplicationDbContext>();

            var app = builder.Build();

            app.UseMiddleware<ApiKeyValidationMiddleware>();
            app.MapControllers();

            app.Run();
        }
    }
}
