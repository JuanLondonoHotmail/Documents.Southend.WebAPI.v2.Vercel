using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MSB.ACP.Portal.Infrastructure.Logging;
using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using MSE.Services.Documents.Southend.Common.Model;
using MSE.Services.Documents.Southend.Converters;
using MSE.Services.Documents.Southend.IOC;
using MSE.Services.Documents.Southend.K2.APIClient;
using MSE.Services.Documents.Southend.Security;
using MSE.Services.Documents.Southend.Services;
using MSE.Services.Documents.Southend.Services.Document;
using MSE.Services.Documents.Southend.Services.Document.Providers;
using MSE.Services.Documents.Southend.Services.Logging;
using MSE.Services.Documents.Southend.Services.PAS;
using MSE.Services.Documents.Southend.Services.ReportIT;
using MSE.Services.Documents.Southend.WebAPI.Infrastructure;
using MSB.EForms.K2.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();
builder.Services.AddProblemDetails();

RegisterApplicationServices(builder.Services, builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
if (!app.Environment.IsDevelopment())
    app.UseHsts();

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
    context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    await next();
});

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();

static void RegisterApplicationServices(IServiceCollection services, IConfiguration configuration)
{
    services.AddSingleton<ICurrentUserResolver, HttpCurrentUserResolver>();
    services.AddSingleton<ISystemResolver, SystemResolver>();
    services.AddScoped<IOCResolver, ServiceProviderResolver>();

    services.AddSingleton<ILoggingService, LoggingService>();
    services.AddSingleton<ILogging<ILog>>(provider => new GenericLogger(
        provider.GetRequiredService<ILoggingService>(),
        new List<string> { "FATAL", "ERROR" }));

    services.AddScoped<IPortalServiceProvidersService, PortalServiceProvidersService>();
    services.AddScoped<ISystemRecordTypeService, SystemRecordTypeService>();
    services.AddScoped<ISpecialityTypeService, SpecialityTypeService>();
    services.AddScoped<IEFormsRepository<Document>, K2EFormRepository>();
    services.AddScoped<CEDDocumentReportingService>();
    services.AddScoped<IDocumentReportingService>(provider => new CachedDocumentReportingService(
        provider.GetRequiredService<CEDDocumentReportingService>(),
        provider.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>()));

    services.AddSingleton<IDocumentConverterAPI>(provider => new DocumentConverterAPI2(
        provider.GetRequiredService<ILogging<ILog>>(),
        configuration["DocumentConverterAPIBaseAddress"] ?? string.Empty,
        configuration["DocumentConverterAPIBaseRoute"] ?? string.Empty));
    services.AddSingleton<IK2API>(_ => new K2WebAPI(
        configuration["K2APIBaseAddress"] ?? string.Empty,
        configuration["K2APIBaseRoute"] ?? string.Empty));

    services.AddKeyedScoped<IDocumentProvider<Document>, CEDDocumentProvider>("CED");
    services.AddKeyedScoped<IDocumentProvider<Document>, CEDMDocumentProvider>("CEDM");
    services.AddKeyedScoped<IDocumentProvider<Document>, K2DocumentProvider>("K2");

    services.AddScoped<SOHPatientService>();
    services.AddScoped<IPatientService>(provider => new CachedPatientService(
        provider.GetRequiredService<SOHPatientService>(), 
        provider.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>()));
    services.AddScoped<IPASAPI>(provider => new CEDPASWebAPI(
        provider.GetRequiredService<ILogging<ILog>>(),
        configuration["APIBaseAddress"] ?? string.Empty,
        configuration["APIBaseRoute"] ?? string.Empty,
        configuration["PASServiceDomain"] ?? string.Empty,
        configuration["PASServiceAccount"] ?? string.Empty,
        configuration["PASServicePassword"] ?? string.Empty));
    services.AddScoped<IDocumentService, SOHDocumentService>();
}
