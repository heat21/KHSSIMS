using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using DAV.Domain.Specifications;
using DAV.Infrastructure.Persistence.Repositories.LMS.ApplicantRegistration;
using System.Collections.Generic;
using static DAV.Domain.Models.VMS.VehicleRegistration;

namespace DAV.Application.Services.ApplicantServices
{
    public class AdditionalLicenseService : IAdditionalLicenseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAdditionalLicenseRepository _additionalLicenseRepository;

        public AdditionalLicenseService(IUnitOfWork unitOfWork, IMapper mapper, IAdditionalLicenseRepository AdditionalLicenseRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _additionalLicenseRepository = AdditionalLicenseRepository;
        }


        public async Task<ResultMessageDto> Create(AdditionalLicenseDto dto)
        {

            var isUnique = await IsRegistrationNumberUniqueAsync(dto.LicenseId, dto.LicenseTypeId);

            if (!isUnique)
            {
                return new ResultMessageDto { Message = "An License And License Type already exists." };
            }
            var ad = _mapper.Map<AdditionalLicense>(dto);
            await _unitOfWork.AdditionalLicenseRepository.CreateAsync(ad);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<bool> IsRegistrationNumberUniqueAsync(int licenseId, int licenseTypeId)
        {
            try
            {
                // Check if there is any applicant with the same FirstName, MiddleName, LastName, and PhoneNumber
                return !await _unitOfWork.AdditionalLicenseRepository
                    .AnyAsync(addtionalLicense => addtionalLicense.LicenseId == licenseId
                                      
               &&addtionalLicense.LicenseTypeId == licenseTypeId);
            }
            catch (Exception ex)
            {
                // Log the exception for debugging purposes
                Console.WriteLine($"Error checking uniqueness: {ex.Message}");
                throw; // Rethrow to handle it higher up
            }
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.AdditionalLicenseRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.AdditionalLicenseRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(AdditionalLicenseDto dto)
        {
            var ac = await _unitOfWork.AdditionalLicenseRepository.GetByIdAsync(dto.AdditionalLicenseId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.AdditionalLicenseRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.AdditionalLicenseId };
        }

        public async Task<ApiItemResponse<AdditionalLicenseDto>> GetAll(Pageable pageable)
        {

            var items = await _additionalLicenseRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<AdditionalLicenseDto>
            {
                Data = _mapper.Map<List<AdditionalLicenseDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }
        public async Task<IReadOnlyList<AdditionalLicenseDto>> GetAllByLicenseId(int licenseId)
        {
            var items = await _additionalLicenseRepository.GetAllByLicenseId(licenseId);
            var list = _mapper.Map<List<AdditionalLicenseDto>>(items);
            return list;
        }

        public async Task<IReadOnlyList<AdditionalLicenseDto>> GetList()
        {
            var list = _mapper.Map<List<AdditionalLicenseDto>>(await _unitOfWork.AdditionalLicenseRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<AdditionalLicenseDto>> GetById(int id)
        {
            var item = await _unitOfWork.AdditionalLicenseRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<AdditionalLicenseDto>
            {
                Data = _mapper.Map<AdditionalLicenseDto>(item)
            };

            return apiItemResponse;
        }

        public async Task<ApiDetailResponse<AdditionalLicenseDto>> GetByLicenseAndLicenseTypeId(int licenseId, int licenseType)
        {
            var spec = new BaseSpecification<AdditionalLicense>(u => u.LicenseId == licenseId && u.LicenseTypeId == licenseType);
            var item = await _unitOfWork.AdditionalLicenseRepository.GetEntityWithSpec(spec);

            var apiItemResponse = new ApiDetailResponse<AdditionalLicenseDto>
            {
                Data = _mapper.Map<AdditionalLicenseDto>(item)
            };

            return apiItemResponse;
        }
    }
}
