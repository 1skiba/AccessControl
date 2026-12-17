using System.Text;
using AccessControlApi.Data;
using AccessControlApi.Data.Seeders;
using AccessControlApi.Hubs;
using AccessControlApi.Middlewares;
using AccessControlApi.Mqtt;
using AccessControlApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace AccessControlApi;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<AccessControlDbContext>(options =>
            options.UseNpgsql(
                builder.Configuration.GetConnectionString("DefaultConnection")));
        
        // Add services to the container.

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        
        // JWT
        var jwtSecret = builder.Configuration["Jwt:Secret"]
            ?? throw new InvalidOperationException("Brak klucza Jwt:Secret w konfiguracji.");

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "AccessControlApi",
                    ValidAudience = builder.Configuration["Jwt:Audience"] ?? "AccessControlApi",
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        builder.Services.AddAuthorization();
        
        builder.Services.Configure<MqttOptions>(builder.Configuration.GetSection("Mqtt"));
        builder.Services.AddScoped<AccessService>();
        builder.Services.AddHostedService<MqttListener>();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IReaderService, ReaderService>();
        builder.Services.AddScoped<ICardService, CardService>();
        builder.Services.AddScoped<IAccessRuleService, AccessRuleService>();
        builder.Services.AddScoped<IAccessGroupService, AccessGroupService>();
        builder.Services.AddScoped<IAccessEventService, AccessEventService>();
        builder.Services.AddSignalR();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("FrontendPolicy", policy =>
            {
                policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        var app = builder.Build();

        // Seed konta admina
        await app.SeedInitialSuperAdminAsync();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();
        
        app.UseCors("FrontendPolicy");

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseMiddleware<MustChangePasswordMiddleware>();

        app.MapControllers();
        app.MapHub<AccessEventHub>("/hubs/access-events");

        await app.RunAsync();
    }
}