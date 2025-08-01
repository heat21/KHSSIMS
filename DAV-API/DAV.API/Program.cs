using Autofac;
using Autofac.Extensions.DependencyInjection;
using DAV.API.Extensions;
using DAV.Application;
using DAV.Infrastructure;
using DAV.Infrastructure.Configuration;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.FileProviders;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using QuestPDF.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add various service modules
builder.Services.AddWebModule();
builder.Services.AddDatabaseModule();
builder.Services.AddSecurityModule();
builder.Services.AddSwaggerModule();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
    });

// Register application and infrastructure services
builder.Services
    .AddApplication()
    .AddInfrastructure();

// Configure Serilog
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// Register AutoMapper with custom profiles
builder.Services.AddAutoMapperModule(new AutoMapperProfileConfiguration());

// Configure large file upload limits
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 1024 * 1024 * 1024; // 1 GB
});
builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 1024 * 1024 * 1024; // 1 GB
});

// Use Autofac
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(container =>
{
    container.RegisterModule(new AutofacModule());
});

// Set PDF license
QuestPDF.Settings.License = LicenseType.Community;

var app = builder.Build();

// Use middleware
app.UseApplicationWeb(app.Environment);
app.UseApplicationSecurity();
app.UseApplicationSwagger();
app.UseAuthorization();
app.MapControllers();

// ✅ Uploads directory logic — portable across local and Docker
var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "uploads");

if (!Directory.Exists(uploadsPath))
{
    Directory.CreateDirectory(uploadsPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads",
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.Append("Access-Control-Allow-Origin", "*");
        ctx.Context.Response.Headers.Append("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
        ctx.Context.Response.Headers.Append("Access-Control-Allow-Headers", "Content-Type, Authorization");
    }
});

// Ensure upload body size is large enough
app.Use(async (context, next) =>
{
    var bodySizeFeature = context.Features.Get<IHttpMaxRequestBodySizeFeature>();
    if (bodySizeFeature != null)
    {
        bodySizeFeature.MaxRequestBodySize = 1024 * 1024 * 1024; // 1 GB
    }
    await next.Invoke();
});

app.Run();
