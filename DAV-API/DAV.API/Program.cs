using Autofac;
using Autofac.Core;
using Autofac.Extensions.DependencyInjection;
using DAV.API.Extensions;
using DAV.Application;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Infrastructure;
using DAV.Infrastructure.Configuration;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.FileProviders;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using QuestPDF.Infrastructure;
using Serilog;
using YourApplication.Infrastructure.Services;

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
		// Use camelCase for JSON properties
		options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
		options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
	});

// Register application and infrastructure services
builder.Services
	.AddApplication()
	.AddInfrastructure();

// Configure Serilog for logging
builder.Host.UseSerilog((context, configuration) =>
	configuration.ReadFrom.Configuration(context.Configuration));

// Register AutoMapper with custom profiles
builder.Services.AddAutoMapperModule(new AutoMapperProfileConfiguration());
//upload
builder.Services.Configure<FormOptions>(options =>
{
	options.MultipartBodyLengthLimit = 1024 * 1024 * 1024; // 1 GB
});
builder.Services.Configure<IISServerOptions>(options =>
{
	options.MaxRequestBodySize = 1024 * 1024 * 1024; // Set the limit to 100MB
});
// Use Autofac as the DI container
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(builder => builder.RegisterModule(new AutofacModule()));

builder.Services.AddHostedService<LicenseExpirationService>();
//builder.Services.AddHostedService<LicenseApplicantService>();

QuestPDF.Settings.License = LicenseType.Community;
var app = builder.Build();



// Use application-specific middleware (custom extensions)
app.UseApplicationWeb(app.Environment);
app.UseApplicationSecurity();
app.UseApplicationSwagger();

// Map controller endpoints
app.MapControllers();
app.UseAuthorization();

var uploadsPath = Path.Combine(builder.Environment.ContentRootPath, "uploads");
if (!Directory.Exists (uploadsPath))
{
	Directory.CreateDirectory (uploadsPath);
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
app.Use(async (context, next) =>
{
	context.Features.Get<IHttpMaxRequestBodySizeFeature>().MaxRequestBodySize = 1024 * 1024 * 1024; // Set the limit to 100MB
	await next.Invoke();
});
// Existing registrations...

app.Run();
