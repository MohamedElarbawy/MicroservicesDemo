using System.Diagnostics;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using MicroservicesDemo.AuthService.Configuration;
using MicroservicesDemo.AuthService.Data;
using MicroservicesDemo.AuthService.Middleware;
using MicroservicesDemo.AuthService.Services;
using MicroservicesDemo.Shared.Constants;
using MicroservicesDemo.Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Service", "AuthService")
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

builder.Host.UseSerilog();

// Configure OpenTelemetry
var serviceName = "MicroservicesDemo.AuthService";
var serviceVersion = "1.0.0";

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource
        .AddService(serviceName: serviceName, serviceVersion: serviceVersion))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddSource(serviceName)
        .AddConsoleExporter())
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddConsoleExporter());

// Add ActivitySource for custom tracing
var activitySource = new ActivitySource(serviceName);
builder.Services.AddSingleton(activitySource);

// Database Configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "auth");
    }));

// Configure JWT Settings
builder.Services.Configure<JwtSettings>(options =>
{
    options.Key = builder.Configuration["Jwt:Key"] 
        ?? throw new InvalidOperationException("JWT Key not configured");
    options.Issuer = builder.Configuration["Jwt:Issuer"] ?? JwtConstants.Issuer;
    options.Audience = builder.Configuration["Jwt:Audience"] ?? JwtConstants.Audience;
    options.ExpirationMinutes = builder.Configuration.GetValue<int>("Jwt:ExpirationMinutes", JwtConstants.TokenExpirationMinutes);
});

// Add Services
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, Services.AuthService>();

// Add FastEndpoints
builder.Services.AddFastEndpoints();
builder.Services.SwaggerDocument(o =>
{
    o.DocumentSettings = s =>
    {
        s.Title = "Auth Service API";
        s.Version = "v1";
        s.Description = "Authentication microservice for user registration, login, and token validation";
    };
});

// Add Health Checks
builder.Services.AddHealthChecks()
    .AddSqlServer(
        connectionString,
        name: "sqlserver",
        tags: new[] { "db", "sql", "sqlserver" });

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure middleware pipeline
app.UseMiddleware<GlobalExceptionHandler>();
app.UseMiddleware<CorrelationIdMiddleware>();

app.UseCors();

app.UseFastEndpoints(c =>
{
    c.Endpoints.RoutePrefix = string.Empty;
});

// Health Checks
app.UseHealthChecksDetailed("/health");

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerGen();
}

Log.Information("AuthService starting on port 5001");

app.Run();
