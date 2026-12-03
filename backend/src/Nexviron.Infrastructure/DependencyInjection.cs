
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Nexviron.Application.Authentication.Interfaces;
using Nexviron.Application.Interfaces;
using Nexviron.Infrastructure.Identity;
using Nexviron.Infrastructure.Persistence;
using Nexviron.Infrastructure.Services;
using System.Text;

namespace Nexviron.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // --------------------------------------------
        // Database Connection
        // --------------------------------------------

        var connectionString =
            Environment.GetEnvironmentVariable("DB_CONNECTION");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "DB_CONNECTION is not configured.");
        }

        services.AddDbContext<NexvironDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });


        services.AddScoped<IServiceService, ServiceService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ITechnologyService, TechnologyService>();
        services.AddScoped<IEnquiryService, EnquiryService>();
        services.AddScoped<ITestimonialService, TestimonialService>();
        services.AddScoped<ITeamMemberService, TeamMemberService>();
        services.AddScoped<IJobPositionService, JobPositionService>();
        services.AddScoped<IJobApplicationService, JobApplicationService>();
        services.AddScoped<IBusinessProfileService, BusinessProfileService>();
        services.AddScoped<ISiteSettingService, SiteSettingService>();
        services.AddHttpContextAccessor();

        // --------------------------------------------
        // ASP.NET Core Identity
        // --------------------------------------------

        services
            .AddIdentityCore<AppUser>()
            .AddRoles<AppRole>()
            .AddEntityFrameworkStores<NexvironDbContext>()
            .AddSignInManager();

        // --------------------------------------------
        // JWT Settings
        // --------------------------------------------

        var jwtSecret =
            Environment.GetEnvironmentVariable("JWT_SECRET");

        var jwtIssuer =
            Environment.GetEnvironmentVariable("JWT_ISSUER")
            ?? "NexvironTechnologies";

        var jwtAudience =
            Environment.GetEnvironmentVariable("JWT_AUDIENCE")
            ?? "NexvironTechnologiesClient";

        if (string.IsNullOrWhiteSpace(jwtSecret))
        {
            throw new InvalidOperationException(
                "JWT_SECRET is not configured.");
        }

        if (Encoding.UTF8.GetByteCount(jwtSecret) < 32)
        {
            throw new InvalidOperationException(
                "JWT_SECRET must contain at least 32 bytes.");
        }

        // --------------------------------------------
        // Authentication and JWT Validation
        // --------------------------------------------

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwtIssuer,
                        ValidAudience = jwtAudience,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(jwtSecret)),

                        ClockSkew = TimeSpan.Zero
                    };
            });

        services.AddAuthorization();

        // --------------------------------------------
        // Authentication Services
        // --------------------------------------------

        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();

        // --------------------------------------------
        // Database Services
        // --------------------------------------------

        services.AddScoped<DatabaseScriptService>();

        return services;
    }
}
