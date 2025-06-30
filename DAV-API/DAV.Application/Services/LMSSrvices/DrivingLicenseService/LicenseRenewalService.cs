using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using DAV.Domain.Specifications;

using Microsoft.EntityFrameworkCore;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Domain.Models.VMS;

namespace DAV.Application.Services.LMSServices.DrivingLicenseService
{
    public class LicenseRenewalService : ILicenseRenewalService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILicenseRenewalRepository _licenseRenewalRepository;
        private readonly ILicenseInjunctionService _licenseInjunctionService;
        private readonly ILicenseService _licenseService;

        public LicenseRenewalService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILicenseRenewalRepository licenseRenewalRepository,
            ILicenseInjunctionService licenseInjunctionService,
            ILicenseService licenseService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _licenseRenewalRepository = licenseRenewalRepository;
            _licenseInjunctionService = licenseInjunctionService;
            _licenseService = licenseService;
        }

        public async Task<ResultMessageDto> Create(LicenseRenewalDto dto)
        {
            // Map the DTO to the LicenseRenewal entity
            var renewal = _mapper.Map<LicenseRenewal>(dto);
            await _unitOfWork.LicenseRenewalRepository.CreateAsync(renewal);

            // Fetch the associated License entity
            var license = await _unitOfWork.LicenseRepository.GetByIdAsync(dto.LicenseId);
            if (license == null)
            {
                return new ResultMessageDto { IsSuccess = false, Message = "License not found." };
            }

            // Check if the ExpirationDate is null
            if (license.ExpirationDate == null)
            {
                return new ResultMessageDto { IsSuccess = false, Message = "License expiration date is missing." };
            }

            // Calculate the years since the last renewal
            var yearsSinceLastRenewal = (DateTime.Today - license.ExpirationDate.Value).TotalDays / 365.25;

            // Flag to track if an injunction was created
            bool isInjunctionCreated = false;

            // If the license has been expired for more than 1 year, create an injunction
            if (yearsSinceLastRenewal > 1)
            {
                var newInjunction = new LicenseInjunction
                {
                    LicenseLevelId = license.LicenseLevelId ?? 0,
                    LicenseId = license.LicenseId,
                    InjunctionStatus = StatusOfInjunction.Injunction,
                    IsInjunctionApproved = true,
                    CreatedBy = dto.CreatedBy,
                    CreatedDate = DateTime.UtcNow,
                    InjunctionDate = DateTime.Today,
                    VehicleInjunctionReasonId = 2,
                    InjunctionDay = 0,
                    InjunctionMonth = 0,
                    InjunctionYear = 0,
                    InjunctionLiftedDay = 0,
                    InjunctionLiftedMonth = 0,
                    InjunctionLiftedYear = 0,
                    InjunctionLetterReceptionDay = 0,
                    InjunctionLetterReceptionMonth = 0,
                    InjunctionLetterReceptionYear = 0,
                    IsInjunctionLiftedApproved = false,
                    ThirdPartyRegistrationId = 1526,
                    LetterHeaderId = 1,
                };

                try
                {
                    // Create the injunction
                    await _unitOfWork.LicenseInjunctionRepository.CreateAsync(newInjunction);

                    // Set IsInjuncted to true ONLY when an injunction is created
                    license.IsInjuncted = true;

                    // Mark that an injunction was created
                    isInjunctionCreated = true;

                    // Update the License entity to reflect the IsInjuncted flag
                    await _unitOfWork.LicenseRepository.UpdateAsync(license);
                }
                catch (DbUpdateException ex)
                {
                    return new ResultMessageDto
                    {
                        IsSuccess = false,
                        Message = $"Database Error: {ex.InnerException?.Message ?? ex.Message}"
                    };
                }
            }

            // Update the ExpirationDate by adding 4 years (regardless of whether an injunction was created)
            license.ExpirationDate = license.ExpirationDate.Value.AddYears(4);

            // Update the License entity to reflect the new expiration date
            await _unitOfWork.LicenseRepository.UpdateAsync(license);

            // Save changes to the database
           // await _unitOfWork.SaveChangesAsync();

            // Return success message based on whether an injunction was created
            if (isInjunctionCreated)
            {
                return new ResultMessageDto
                {
                    IsSuccess = true,
                    Message = "License renewal created successfully, but an injunction has been issued due to expiration exceeding 1 year."
                };
            }
            else
            {
                return new ResultMessageDto
                {
                    IsSuccess = true,
                    Message = "License renewal created successfully."
                };
            }
        }
        public async Task<ResultMessageDto> Delete(int id)
        {
            var licenseRenewal = await _unitOfWork.LicenseRenewalRepository.GetByIdAsync(id);

            if (licenseRenewal != null)
            {
                await _unitOfWork.LicenseRenewalRepository.DeleteAsync(licenseRenewal);
                return new ResultMessageDto { IsSuccess = true, Message = "Item deleted successfully", Id = id };
            }

            return new ResultMessageDto { IsSuccess = false, Message = "Item not found", Id = id };
        }

        public async Task<ResultMessageDto> Edit(LicenseRenewalDto dto)
        {
            var licenseRenewal = await _unitOfWork.LicenseRenewalRepository.GetByIdAsync(dto.LicenseRenewalId);

            if (licenseRenewal != null)
            {
                _mapper.Map(dto, licenseRenewal);
                await _unitOfWork.LicenseRenewalRepository.UpdateAsync(licenseRenewal);
                return new ResultMessageDto { IsSuccess = true, Message = "Item updated successfully", Id = licenseRenewal.LicenseRenewalId };
            }

            return new ResultMessageDto { IsSuccess = false, Message = "Item not found", Id = dto.LicenseRenewalId };
        }

        public async Task<ApiItemResponse<LicenseRenewalDto>> GetAll(Pageable pageable)
        {
            var items = await _licenseRenewalRepository.GetPageable(pageable);

            return new ApiItemResponse<LicenseRenewalDto>
            {
                Data = _mapper.Map<List<LicenseRenewalDto>>(items.Content),
                Meta = new Meta { Pagination = _mapper.Map<Pagination>(items) }
            };
        }

        public async Task<IReadOnlyList<LicenseRenewalDto>> GetList()
        {
            var list = _mapper.Map<List<LicenseRenewalDto>>(await _unitOfWork.LicenseRenewalRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<LicenseRenewalDto>> GetById(int id)
        {
            var item = await _unitOfWork.LicenseRenewalRepository.GetByIdAsync(id);

            return new ApiDetailResponse<LicenseRenewalDto>
            {
                Data = _mapper.Map<LicenseRenewalDto>(item)
            };
        }

        public async Task<ApiDetailResponse<LicenseRenewalDto>> GetByPaymentId(int id)
        {
            var spec = new BaseSpecification<LicenseRenewal>(u => u.PaymentOrderId == id);
            var item = await _unitOfWork.LicenseRenewalRepository.GetEntityWithSpec(spec);

            return new ApiDetailResponse<LicenseRenewalDto>
            {
                Data = _mapper.Map<LicenseRenewalDto>(item)
            };
        }
    }
}
