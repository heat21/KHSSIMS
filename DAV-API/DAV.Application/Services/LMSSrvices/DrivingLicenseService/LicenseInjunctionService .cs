using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using DAV.Domain.Specifications;
using DAV.Infrastructure.Persistence.Repositories.LMS.DrivingLicense;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Collections.Generic;
using DAV.Infrastructure.Utility;
//XAPI


namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public class LicenseInjunctionService : ILicenseInjunctionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILicenseInjunctionRepository _licenseInjunctionRepository;



        public LicenseInjunctionService(IUnitOfWork unitOfWork, IMapper mapper, ILicenseInjunctionRepository licenseInjunctionRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _licenseInjunctionRepository = licenseInjunctionRepository;
        }


        public async Task<ResultMessageDto> Create(LicenseInjunctionDto dto)
        {
            // 1. Validate input
            if (dto == null)
            {
                return new ResultMessageDto()
                {
                    Message = "Invalid input data."
                };
            }

            // 2. Check practical exam score (if applicable)
            if (dto.LiftingTypes == TypesOfLiftingInjunction.ByPracticalExam &&
                dto.practicalExamScore.HasValue &&
                dto.practicalExamScore < 74)
            {
                return new ResultMessageDto()
                {
                    Message = "Item was not created because the Practical Exam Score is less than 74."
                };
            }

            // 3. Fetch the associated license
            var license = await _unitOfWork.LicenseRepository.GetByIdAsync(dto.LicenseId);
            if (license == null)
            {
                return new ResultMessageDto()
                {
                    Message = "License not found."
                };
            }

            // 4. Map DTO to entity
            var f = _mapper.Map<LicenseInjunction>(dto);

            // 5. Update IsInjuncted based on InjunctionStatus
            if (dto.InjunctionStatus == StatusOfInjunction.Injunction)
            {
                license.IsInjuncted = true;
            }
            else if (dto.InjunctionStatus == StatusOfInjunction.InjunctionLifted &&
                     dto.LiftingTypes == TypesOfLiftingInjunction.LiftByThirdPart)
            {
                license.IsInjuncted = false;
            }

            // 6. Handle expiration date update for certain lifting types
            if (dto.InjunctionStatus == StatusOfInjunction.InjunctionLifted &&
        (dto.LiftingTypes == TypesOfLiftingInjunction.ByPracticalExam ||
         dto.LiftingTypes == TypesOfLiftingInjunction.ByApproval))
            {
                license.IsInjuncted = false;

                if (license.ExpirationDate.HasValue)
                {
                    DateTime originalExpiration = license.ExpirationDate.Value;
                    DateTime today = DateTime.Today;

                    if (originalExpiration > today)
                    {
                        license.ExpirationDate = originalExpiration;
                    }
                    else
                    {
                        // Calculate years to add
                        double exactYears = (today - originalExpiration).TotalDays / 365.25;
                        int n = (int)Math.Floor(exactYears / 4);
                        int periodsToAdd = n + 1;
                        int yearsToAdd = 4 * periodsToAdd;

                        // Update Gregorian date
                        var newExpirationDate = new DateTime(
                            originalExpiration.Year + yearsToAdd,
                            originalExpiration.Month,
                            originalExpiration.Day
                        );

                        if (newExpirationDate <= today)
                        {
                            yearsToAdd += 4; // Add 4 more years if still in past
                            newExpirationDate = newExpirationDate.AddYears(4);
                        }

                        license.ExpirationDate = newExpirationDate;

                        // Update Ethiopian year by same duration
                        if (license.ExpirationYear > 0) // If Ethiopian year exists
                        {
                            license.ExpirationYear += yearsToAdd;
                        }
                        // If Ethiopian year wasn't set, leave it unchanged
                        // (or initialize with default if needed)
                    }
                }
            }

            // 7. Save changes
            await _unitOfWork.LicenseInjunctionRepository.CreateAsync(f);
            await _unitOfWork.LicenseRepository.UpdateAsync(license);
            // await _unitOfWork.SaveChangesAsync(); // Uncomment if needed

            // 8. Return success
            return new ResultMessageDto()
            {
                Message = "Item is created successfully",
            };
        }
        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.LicenseInjunctionRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.LicenseInjunctionRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(LicenseInjunctionDto dto)
        {
            var ac = await _unitOfWork.LicenseInjunctionRepository.GetByIdAsync(dto.LicenseInjunctionId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.LicenseInjunctionRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.LicenseInjunctionId };
        }

        public async Task<ApiItemResponse<LicenseInjunctionDto>> GetAll(Pageable pageable)
        {

            var items = await _licenseInjunctionRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<LicenseInjunctionDto>
            {
                Data = _mapper.Map<List<LicenseInjunctionDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }
        //public async Task<ApiDetailResponse<LicenseInjunctionDto>> GetByLicenseId(int licenseId)
        //{
        //    var response = new ApiDetailResponse<LicenseInjunctionDto>();

        //    var existingInjunction = await _licenseInjunctionRepository
        //                                           .Where(x => x.LicenseId == licenseId)
        //                                           .FirstOrDefaultAsync();

        //    if (existingInjunction == null)
        //    {
        //        response.Success = false;
        //        response.Message = "No injunction found for the given License ID.";
        //        return response;
        //    }

        //    // Convert entity to DTO
        //    var dto = new LicenseInjunctionDto
        //    {
        //        LicenseInjunctionId = existingInjunction.Id,
        //        LicenseId = existingInjunction.LicenseId,
        //        InjunctionStatus = existingInjunction.InjunctionStatus,
        //        IsInjunctionApproved = existingInjunction.IsInjunctionApproved,
        //        InjunctionDate = existingInjunction.InjunctionDate,
        //        InjunctionLetterReceptionDate = existingInjunction.InjunctionLetterReceptionDate,
        //        InjunctionLiftedDate = existingInjunction.InjunctionLiftedDate
        //    };

        //    response.Data = dto;
        //    response.Success = true;
        //    return response;
        //}

        public async Task<IReadOnlyList<LicenseInjunctionDto>> GetList()
        {
            var list = _mapper.Map<List<LicenseInjunctionDto>>(await _unitOfWork.LicenseInjunctionRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<LicenseInjunctionDto>> GetById(int id)
        {
            var item = await _unitOfWork.LicenseInjunctionRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<LicenseInjunctionDto>
            {
                Data = _mapper.Map<LicenseInjunctionDto>(item)
            };

            return apiItemResponse;
        }
        public async Task<ApiDetailResponse<List<LicenseInjunctionDto>>> GetByLicenseId(int licenseId)
        {
            var injunctions = await _unitOfWork.LicenseInjunctionRepository.GetByLicenseId(licenseId);

            return new ApiDetailResponse<List<LicenseInjunctionDto>>
            {
                Data = injunctions.Select(x => new LicenseInjunctionDto
                {
                    LicenseInjunctionId = x.LicenseInjunctionId,
                    LicenseId = x.LicenseId,
                    InjunctionStatus = x.InjunctionStatus,
                    CreatedBy = x.CreatedBy
                }).ToList()
            };
        }


        //public ApiDetailResponse<List<LookUpReadModel>> GetlicenseTypeCauses(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetlicenseTypeCauses(language);
        //        var how = _mapper.Map<List<LookUpReadModel>>(ho);
        //        var apiItemResponse = new ApiDetailResponse<List<LookUpReadModel>>
        //        {
        //            Data = how
        //        };
        //        return apiItemResponse;
        //    }
        //    catch (Exception ex)
        //    {

        //        throw new Exception(ex.Message);
        //    }
        //}
    }
}
