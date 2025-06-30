//// Infrastructure/Services/LicenseApplicantService.cs
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using DAV.Domain.Common.UnitOfWork;
//using DAV.Domain.Specifications;
//using DAV.Domain.Models.LMS.DrivingLicense;
//using DAV.Domain.Models.LMS.ApplicantRegistration;
//using Microsoft.Extensions.Configuration;
//using AutoMapper;
//using Microsoft.EntityFrameworkCore;

//namespace YourApplication.Infrastructure.Services;

//public class LicenseApplicantService : BackgroundService
//{
//    private readonly ILogger<LicenseApplicantService> _logger;
//    private readonly IUnitOfWork _unitOfWork;
//    private readonly IConfiguration _configuration;
//    private readonly IMapper _mapper;
//    private TimeSpan _checkInterval;

//    public LicenseApplicantService(
//        IUnitOfWork unitOfWork,
//        ILogger<LicenseApplicantService> logger,
//        IConfiguration configuration,
//        IMapper mapper)
//    {
//        _logger = logger;
//        _unitOfWork = unitOfWork;
//        _configuration = configuration;
//        _mapper = mapper;
//        UpdateCheckInterval();
//    }

//    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//    {
//        _logger.LogInformation("License Applicant Service started.");

//        while (!stoppingToken.IsCancellationRequested)
//        {
//            try
//            {
//                if (_configuration.GetValue<bool>("BackgroundServices:LicenseApplicant:EnableService"))
//                {
//                    await ProcessLicenses();
//                }
//                await Task.Delay(_checkInterval, stoppingToken);
//                UpdateCheckInterval();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error processing license applicants");
//                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
//            }
//        }

//        _logger.LogInformation("License Applicant Service stopped.");
//    }

//    private void UpdateCheckInterval()
//    {
//        _checkInterval = TimeSpan.FromHours(
//            _configuration.GetValue<double>("BackgroundServices:LicenseApplicant:CheckIntervalHours"));
//    }

//    private async Task ProcessLicenses()
//    {
//        var batchSize = _configuration.GetValue<int>("BackgroundServices:LicenseApplicant:BatchSize");
//        var spec = new BaseSpecification<License>(l =>
//            (l.ApplicantId == null || l.ApplicantId == 0) &&
//            !string.IsNullOrEmpty(l.Email) &&
//            !string.IsNullOrEmpty(l.PhoneNumber));
//        // Get queryable and apply paging
//        var query = _unitOfWork.LicenseRepository.GetQueryable(spec)
//            .OrderBy(l => l.LicenseId)  // Always order when paging
//            .Take(batchSize);

//        var licenses = await query.ToListAsync();
//        var systemUserId = _configuration.GetValue<int>("SystemSettings:SystemUserId");

//        foreach (var license in licenses)
//        {
//            {
//                try
//                {
//                    await _unitOfWork.BeginTransactionAsync();

//                    var existingApplicant = await _unitOfWork.ApplicantRepository.GetAsync(
//                        a => a.Email == license.Email && a.PhoneNumber == license.PhoneNumber);

//                    if (existingApplicant == null)
//                    {
//                        var newApplicant = _mapper.Map<Applicant>(license);
//                        newApplicant.CreatedBy = systemUserId.ToString();
//                        newApplicant.CreatedDate = DateTime.UtcNow;

//                        await _unitOfWork.ApplicantRepository.CreateAsync(newApplicant);
//                        license.ApplicantId = newApplicant.ApplicantId;
//                        license.FirstName = newApplicant.FirstName;
//                        license.MiddleName = newApplicant.MiddleName;
//                        license.LastName = newApplicant.LastName;
//                        license.FirstNameEnglish = newApplicant.FirstNameEnglish;
//                        license.MiddleNameEnglish = newApplicant.MiddleNameEnglish;
//                        license.LastNameEnglish = newApplicant.LastNameEnglish;
//                        license.PhoneNumber = newApplicant.PhoneNumber;
//                        license.Email = newApplicant.Email;
//                        license.LicenseTypeId = newApplicant.LicenseTypeId;
//                        license.LicenseLevelId = newApplicant.LicenseLevelId;
//                        license.CountryId = newApplicant.CountryId;
//                        license.RegionId = newApplicant.RegionId;
//                        license.ZoneId = newApplicant.ZoneId;
//                        license.WeredaId = newApplicant.WeredaId;
//                        license.KebeleName = newApplicant.KebeleName;
//                        license.BirthDate = newApplicant.BirthDate;
//                        license.TrainingCenterId = newApplicant.TrainingCenterId;
//                    }
//                    else
//                    {
//                        license.ApplicantId = existingApplicant.ApplicantId;
//                    }

//                    await _unitOfWork.LicenseRepository.UpdateAsync(license);

//                    if (!await _unitOfWork.StrictCommitAsync())
//                    {
//                        _logger.LogError($"Transaction failed for license {license.LicenseId}");
//                    }
//                }
//                catch (Exception ex)
//                {
//                    await _unitOfWork.RollbackAsync();
//                    _logger.LogError(ex, $"Failed to process license {license.LicenseId}");
//                }
//            }
//        }
//    }
//}