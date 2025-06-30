using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Specifications;
using DAV.Domain.Models.LMS.DrivingLicense;
using Microsoft.Extensions.Configuration;

namespace YourApplication.Infrastructure.Services;

public class LicenseExpirationService : BackgroundService
{
    private readonly ILogger<LicenseExpirationService> _logger;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;
   // private readonly IConfiguration _config;
    private readonly TimeSpan _checkInterval = TimeSpan.FromHours(24); // Daily check

    public LicenseExpirationService(
        IUnitOfWork unitOfWork,
        ILogger<LicenseExpirationService> logger,
        IConfiguration configuration)
    {
        _logger = logger;
       // _config = config;
        _unitOfWork = unitOfWork;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("License Injunction Service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessLicenses();
                await Task.Delay(_checkInterval, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing license injunctions");
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken); // Wait before retry
            }
        }

        _logger.LogInformation("License Injunction Service stopped.");
    }

    private async Task ProcessLicenses()
    {
        var cutoffDate = DateTime.UtcNow.Date.AddYears(-1);
        var spec = new BaseSpecification<License>(l =>
            l.ExpirationDate != null &&
            l.ExpirationDate < cutoffDate &&
            !l.IsInjuncted);

        var expiredLicenses = await _unitOfWork.LicenseRepository.ListAsync(spec);
        var systemUserId = _configuration.GetValue<int>("SystemSettings:SystemUserId");

        foreach (var license in expiredLicenses)
        {
            var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var injunction = new LicenseInjunction
                {
                    LicenseLevelId = license.LicenseLevelId ?? 2,
                    LicenseId = license.LicenseId,
                    InjunctionStatus = StatusOfInjunction.Injunction,
                    IsInjunctionApproved = true,
                    CreatedBy = systemUserId.ToString(),
                    CreatedDate = DateTime.UtcNow,
                    InjunctionDate = DateTime.Today,
                    VehicleInjunctionReasonId = 2,
                    InjunctionDay = DateTime.Today.Day,
                    InjunctionMonth = DateTime.Today.Month,
                    InjunctionYear = DateTime.Today.Year,
                };
                await _unitOfWork.LicenseInjunctionRepository.CreateAsync(injunction);
                license.IsInjuncted = true;
                await _unitOfWork.LicenseRepository.UpdateAsync(license);

                if (!await _unitOfWork.boolCommitAsync())
                {
                    _logger.LogError($"Failed to commit changes for license {license.LicenseId}");
                }
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, $"Failed to process license {license.LicenseId}");
            }
        }
    }
}