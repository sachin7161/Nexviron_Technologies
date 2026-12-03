
using DotNetEnv;
using Microsoft.OpenApi;
using Nexviron.Infrastructure;
using Nexviron.Infrastructure.Persistence;
using Serilog;

Env.Load();

// --------------------------------------------
// Logging Configuration
// --------------------------------------------

var logLevel =
    Environment.GetEnvironmentVariable("LOG_LEVEL")
    ?? "Information";

var efCoreLogLevel =
    Environment.GetEnvironmentVariable("EF_CORE_LOG_LEVEL")
    ?? "Warning";

if (!Enum.TryParse<Serilog.Events.LogEventLevel>(
        logLevel, true, out var applicationLogLevel))
{
    applicationLogLevel = Serilog.Events.LogEventLevel.Information;
}

if (!Enum.TryParse<Serilog.Events.LogEventLevel>(
        efCoreLogLevel, true, out var efCoreLevel))
{
    efCoreLevel = Serilog.Events.LogEventLevel.Warning;
}

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Is(applicationLogLevel)
    .MinimumLevel.Override(
        "Microsoft.EntityFrameworkCore.Database.Command",
        efCoreLevel)
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    // --------------------------------------------
    // Register Services
    // --------------------------------------------

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddHttpContextAccessor();

    // Infrastructure: DbContext, Identity, JWT, Services
    builder.Services.AddInfrastructure(builder.Configuration);

    // --------------------------------------------
    // CORS
    // --------------------------------------------

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AngularClient", policy =>
        {
            policy
                .WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
    });

    // --------------------------------------------
    // Swagger + JWT Authorization
    // --------------------------------------------

    builder.Services.AddEndpointsApiExplorer();


    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "CitizenServices API",
            Version = "v1",
            Description = "CitizenServices Backend API"
        });

        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your JWT access token."
        });

        options.AddSecurityRequirement(document =>
            new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
    });


    builder.Services.AddSwaggerGen();

    var app = builder.Build();

    // --------------------------------------------
    // Middleware
    // --------------------------------------------

    //app.UseMiddleware<Nexviron.API.Middleware.ExceptionMiddleware>();

    app.UseSwagger();
    app.UseSwaggerUI();

    app.UseHttpsRedirection();

    app.UseCors("AngularClient");

    app.UseStaticFiles();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    // --------------------------------------------
    // Automatic Database Initialization
    // --------------------------------------------

    await DatabaseInitializer.InitializeAsync(app.Services);

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Nexviron Technologies API terminated unexpectedly.");
}
finally
{
    await Log.CloseAndFlushAsync();
}
