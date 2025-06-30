//using AutoMapper;
//using DAV.Application.Common;
//using DAV.Application.Common.ApiResponse;
//using DAV.Application.Dtos;
//using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
//using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
//using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
//using DAV.Application.Dtos.Settings;
//using DAV.Application.Dtos.VMS.VMSSetting;
//using DAV.Application.Dtos.VMS;
//using DAV.Application.Services.ApplicantServices;
//using DAV.Application.Services.AuthServices;
//using DAV.Domain.Common.Pagination;
//using DAV.Domain.Common.UnitOfWork;
//using DAV.Domain.Models;
//using DAV.Domain.Models.LMS.ApplicantRegistration;
//using DAV.Domain.Models.LMS.DrivingLicense;
//using DAV.Domain.Models.LMS.Examination.Schedule;
//using DAV.Domain.Models.Settings;
//using DAV.Domain.Models.VMS;
//using DAV.Domain.Models.VMS.VMSSetting;
//using DAV.Domain.Repositories.LMS.DrivingLicense;
//using DAV.Domain.Specifications;
//using Microsoft.EntityFrameworkCore;
//using static System.Runtime.InteropServices.JavaScript.JSType;
//using System.ComponentModel;
//using Microsoft.AspNetCore.Http.HttpResults;
//using DAV.Domain.Models.LMS;
//using License = DAV.Domain.Models.LMS.DrivingLicense.License;

//namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
//{
//    public class LicenseService : ILicenseService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;
//        private readonly ILicenseRepository _LicenseRepository;
//        private readonly ILicenseInjunctionService _LicenseInjunctionService;
//        private readonly IUserService _userService;

//        public LicenseService(IUnitOfWork unitOfWork, IMapper mapper, ILicenseRepository LicenseRepository, ILicenseInjunctionService licenseInjunctionService, IUserService userService)
//        {
//            _unitOfWork = unitOfWork;
//            _mapper = mapper;
//            _LicenseRepository = LicenseRepository;
//            _LicenseInjunctionService = licenseInjunctionService;
//            _userService = userService;
//        }


//		public async Task<ResultMessageDto> Create(LicenseDto dto)
//		{
//			try
//			{
//				// Step 1: Validate Unique Registration Number for New Licenses
//				if (dto.RegistrationType == RegistrationType.NewLicense)
//				{
//					var isUnique = await IsRegistrationNumberUniqueAsync(dto.ApplicantId, dto.LicenseTypeId);
//					if (!isUnique)
//					{
//						return new ResultMessageDto
//						{
//							Message = "The same ApplicantId and LicenseTypeId already exists for this License Registration. Please choose a different one."
//						};
//					}
//				}

//				// Step 2: Handle Transfer License Logic
//				if (dto.RegistrationType == RegistrationType.TransferLicense)
//				{
//					var result = await HandleTransferLicenseAsync(dto);
//					if (!result.IsSuccess)
//					{
//						return result;
//					}
//				}
//				else
//				{
//					// Step 3: Normal License Creation
//					var normalLicense = _mapper.Map<Domain.Models.LMS.DrivingLicense.License>(dto);
//					normalLicense.CreatedDate = DateTime.UtcNow;

//					await _unitOfWork.LicenseRepository.CreateAsync(normalLicense);

//					return new ResultMessageDto { IsSuccess = true, Message = "License is created successfully." };
//				}
//			}
//			catch (Exception ex)
//			{
//				Console.WriteLine($"Error creating license: {ex.Message}");
//				return new ResultMessageDto { Message = "An error occurred while creating the license." };
//			}

//			return new ResultMessageDto { IsSuccess = true, Message = "Operation completed successfully." };
//		}

//		private async Task<ResultMessageDto> HandleTransferLicenseAsync(LicenseDto dto)
//		{
//			var savedLicense = await _unitOfWork.LicenseRepository.GetByIdAsync(dto.LicenseId);
//			if (savedLicense == null)
//			{
//				return new ResultMessageDto { Message = "Failed to find the License entity." };
//			}

//			if (dto.LastRenewalDate.HasValue)
//			{
//				var yearsSinceLastRenewal = (DateTime.Today - dto.LastRenewalDate.Value).TotalDays / 365.25;
//				if (yearsSinceLastRenewal > 5)
//				{
//					var trainingCenter = await _unitOfWork.TrainingCenterRepository.GetByIdAsync(savedLicense.TrainingCenterId);
//					if (trainingCenter == null)
//					{
//						return new ResultMessageDto { Message = "Training Center not found." };
//					}

//					var newApplicant = new Applicant
//					{
//						FirstName = savedLicense.FirstName,
//						FirstNameEnglish = savedLicense.FirstNameEnglish,
//						MiddleName = savedLicense.MiddleName,
//						MiddleNameEnglish = savedLicense.MiddleNameEnglish,
//						LastName = savedLicense.LastName,
//						LastNameEnglish = savedLicense.LastNameEnglish,
//						BirthDate = savedLicense.BirthDate,
//						Gender = savedLicense.Gender,
//						RegionId = savedLicense.RegionId,
//						ZoneId = savedLicense.ZoneId,
//						WeredaId = savedLicense.WeredaId,
//						KebeleId = savedLicense.KebeleId,
//						LicenseLevelId = savedLicense.LicenseLevelId ?? 0,
//						LicenseTypeId = savedLicense.LicenseTypeId,
//						PhoneNumber = savedLicense.PhoneNumber,
//						Email = savedLicense.Email,
//						TrainingCenterId = savedLicense.TrainingCenterId,
//						RegistrationDate = DateTime.UtcNow,
//                        CreatedBy= savedLicense.CreatedBy,
//                        BirthPlace= "NA",
//                        LicenseLevel= savedLicense.LicenseLevel,
//                        LicenseType= savedLicense.LicenseType,
//						TrainingCenter = trainingCenter,

//					};

//					var createdApplicant = await _unitOfWork.ApplicantRepository.CreateAndGetAsync(newApplicant);
//					if (createdApplicant == null)
//					{
//						return new ResultMessageDto { Message = "Failed to create Applicant entity." };
//					}

//					var license = new License
//					{
//						ApplicantId = createdApplicant.ApplicantId,
//						LicenseTypeId = dto.LicenseTypeId,
//						LicenseLevelId = dto.LicenseLevelId,
//						ExpirationDate = DateTime.UtcNow.AddYears(4),
//						CreatedDate = DateTime.UtcNow,
//                        FirstName= createdApplicant.FirstName,
//                        FirstNameEnglish= createdApplicant.FirstNameEnglish,
//                        MiddleName= createdApplicant.MiddleName,
//                        MiddleNameEnglish= createdApplicant.MiddleNameEnglish,
//                        LastName= createdApplicant.LastName,
//                        LastNameEnglish= createdApplicant.LastNameEnglish,
//                        PhoneNumber= createdApplicant.PhoneNumber,
//                        BirthDate= createdApplicant.BirthDate,
//                        BirthDay= createdApplicant.Date,
//                        BirthMonth= createdApplicant.Month,
//                        BirthYear= createdApplicant.Year,
//                        WeredaId   = createdApplicant.WeredaId,
//                        CountryId=  createdApplicant.CountryId,
//                        RegionId=   createdApplicant.RegionId,
//                        ZoneId= createdApplicant.ZoneId,
//                        HouseNumber=  createdApplicant.HouseNumber,
//                        Email=  createdApplicant.Email,
//                        OldLicenseNumber=dto.OldLicenseNumber,
//                        LastGivenDate=dto.LastGivenDate,
//                        LastGivenDay=dto.LastGivenDay,
//                        LastGivenMonth=dto.LastGivenMonth,
//                        LastRenewalDate=dto.LastRenewalDate,
//						LastRenewalDay = dto.LastRenewalDay,
//						LastRenewalMonth = dto.LastRenewalMonth,
//						LastRenewalYear = dto.LastRenewalYear,
//                        CreatedBy= createdApplicant.CreatedBy,
//                        LicenseNumber =dto.LicenseNumber,
//                        SupplierPlace=dto.SupplierPlace,
//                        LicenseType=createdApplicant.LicenseType,


//					};

//				var createrdLicense=	await _unitOfWork.LicenseRepository.CreateAndGetAsync(license);

//					var injunctionDto = new LicenseInjunctionDto
//					{
//						LicenseId = createrdLicense.LicenseId,
//						InjunctionStatus = StatusOfInjunction.Injunction,
//						IsInjunctionApproved = true
//					};

//					await _LicenseInjunctionService.Create(injunctionDto);

//					return new ResultMessageDto
//					{
//						IsSuccess = true,
//						Message = "License transfer with injunction created successfully."
//					};
//				}
//			}

//			return new ResultMessageDto { IsSuccess = true, Message = "License transfer completed successfully." };
//		}



//		public async Task<bool> IsTransferLicenseUniqueAsync(string? phoneNumber, string? fullName, int licenseTypeId, string? oldLicence)
//        {
//            try
//            {
//                // Check if any license matches the given conditions
//                return !await _unitOfWork.LicenseRepository
//                    .AnyAsync(l => l.OldLicenseNumber == oldLicence &&
//                        l.PhoneNumber == phoneNumber &&
//                        l.LicenseTypeId == licenseTypeId &&
//                        (l.FirstName + " " + l.MiddleName + " " + l.LastName) == fullName
//                    );
//            }
//            catch (Exception ex)
//            {
//                // Log the exception for debugging purposes
//                Console.WriteLine($"Error checking license uniqueness: {ex.Message}");
//                throw; // Rethrow the exception to propagate the error
//            }
//        }

//        public async Task<bool> IsRegistrationNumberUniqueAsync(int? applicantId, int licenseTypeId)
//        {
//            try
//            {
//                // Check if there is any applicant that matches the given ApplicantId
//                // If ApplicantId is provided (i.e., it has a value), check for its existence in the repository.
//                return applicantId.HasValue && !await _unitOfWork.LicenseRepository
//                     .AnyAsync(applicant => applicant.ApplicantId == applicantId
//                                        && applicant.LicenseTypeId == licenseTypeId
//                    );
//            }
//            catch (Exception ex)
//            {
//                // Log the exception for debugging purposes
//                Console.WriteLine($"Error checking registration number uniqueness: {ex.Message}");
//                throw; // Rethrow the exception to handle it higher up in the call stack
//            }
//        }
//        public async Task<IReadOnlyList<LicenseDto>> GetListS()
//        {
//            // Get the most recent records from the repository
//            var recentApplicants = await _unitOfWork.LicenseRepository.GetMostRecent();

//            // Map the entities to DTOs
//            var list = _mapper.Map<IReadOnlyList<LicenseDto>>(recentApplicants);

//            return list;
//        }

//        public async Task<ResultMessageDto> Delete(int id)
//        {
//            var ac = await _unitOfWork.LicenseRepository.GetByIdAsync(id);
//            if (ac != null)
//            {
//                await _unitOfWork.LicenseRepository.DeleteAsync(ac);
//            }

//            return new ResultMessageDto { Message = "Item is deleted successfully", Id = id };
//        }

//        public async Task<ResultMessageDto> Edit(LicenseDto dto)
//        {
//            // Step 1: Retrieve the License entity
//            var license = await _unitOfWork.LicenseRepository.GetByIdAsync(dto.LicenseId);
//            if (license == null)
//            {
//                return new ResultMessageDto { Message = "License not found.", IsSuccess = false };
//            }

//            // Step 2: Check if the license is already transferred
//            if (license.IsTransfered)
//            {
//                return new ResultMessageDto { Message = "This License is already transferred; editing is not allowed.", IsSuccess = false };
//            }

//            // Step 3: Retrieve LicenseInjunction based on LicenseId
//            var licenseInjunction = await _unitOfWork.LicenseInjunctionRepository.GetByLicenseIdAsync(license.LicenseId);

//            // Step 4: Check if there is an active injunction
//            if (licenseInjunction?.IsInjunctionApproved == true)
//            {
//                return new ResultMessageDto { Message = "This License is currently under an approved injunction and cannot be updated.", IsSuccess = false };
//            }

//            // Step 5: Map changes from DTO and update the license
//            _mapper.Map(dto, license);
//            await _unitOfWork.LicenseRepository.UpdateAsync(license);

//            return new ResultMessageDto { Message = "License updated successfully.", Id = license.LicenseId, IsSuccess = true };
//        }



//        public async Task<ApiItemResponse<LicenseDto>> GetAll(Pageable pageable)
//        {
//            var items = await _LicenseRepository.GetPageable(pageable);
//            var apiItemResponse = new ApiItemResponse<LicenseDto>
//            {
//                Data = _mapper.Map<List<LicenseDto>>(items.Content),
//                Meta = new Meta
//                {
//                    Pagination = _mapper.Map<Pagination>(items)
//                }
//            };

//            return apiItemResponse;
//        }

//        public async Task<IReadOnlyList<LicenseDto>> GetList()
//        {
//            var entities = await _unitOfWork.LicenseRepository.GetAsync();
//            var list = _mapper.Map<List<LicenseDto>>(entities);
//            return list;

//        }

//        public async Task<ApiDetailResponse<LicenseDto>> GetById(int id)
//        {
//            var item = await _unitOfWork.LicenseRepository.GetByIdAsync(id);
//            var apiItemResponse = new ApiDetailResponse<LicenseDto>
//            {
//                Data = _mapper.Map<LicenseDto>(item)
//            };

//            return apiItemResponse;
//            var data = _mapper.Map<LicenseDto>(item);

//            if (!string.IsNullOrEmpty(item.CreatedBy))
//            {
//                var createdBy = await _userService.GetByUserName(item.CreatedBy);
//                if (createdBy != null)
//                {
//                    data.RegistredFullName = $"{createdBy.FirstName} {createdBy.MiddleName} {createdBy.LastName}";
//                }
//                else
//                {
//                    data.RegistredFullName = " ";
//                }
//            }
//            else
//            {
//                data.RegistredFullName = " ";
//            }

//            if (!string.IsNullOrEmpty(item.ModifiedBy))
//            {
//                var createdBy = await _userService.GetByUserName(item.ModifiedBy);
//                if (createdBy != null)
//                {
//                    data.VerifiedByFullName = $"{createdBy.FirstName} {createdBy.MiddleName} {createdBy.LastName}";
//                }
//                else
//                {
//                    data.VerifiedByFullName = "Unknown Modifier";
//                }
//            }
//            else
//            {
//                data.VerifiedByFullName = "Unknown Modifier";
//            }
//        }


//        public async Task<IReadOnlyList<LicenseDto>> GetListById(int id)
//        {
//            var list = new List<LicenseDto>();
//            var item = await _unitOfWork.LicenseRepository.GetByIdAsync(id);

//            if (item is not null)
//            {
//                var data = _mapper.Map<LicenseDto>(item);
//                list.Add(data);
//            }

//            return list;
//        }

//        public async Task<ApiDetailResponse<LicenseDto>> GetByPaymentId(int id)
//        {
//            var spec = new BaseSpecification<Domain.Models.LMS.DrivingLicense.License>(u => u.PaymentOrderId == id);
//            var item = await _unitOfWork.LicenseRepository.GetEntityWithSpec(spec);
//            var apiItemResponse = new ApiDetailResponse<LicenseDto>
//            {
//                Data = _mapper.Map<LicenseDto>(item)
//            };

//            return apiItemResponse;
//        }
//        public async Task<ApiDetailResponse<LicenseDto>> GetByApplicantId(int id)
//        {
//            var spec = new BaseSpecification<Domain.Models.LMS.DrivingLicense.License>(u => u.ApplicantId == id);
//            var item = await _unitOfWork.LicenseRepository.GetEntityWithSpec(spec);
//            var apiItemResponse = new ApiDetailResponse<LicenseDto>
//            {
//                Data = _mapper.Map<LicenseDto>(item)
//            };

//            return apiItemResponse;
//        }
//        public async Task<List<LicenseDto>> GetFiltered(LicenseSearchDto searchDto)
//        {
//            // Directly fetch applicants based on the ApplicantId from the searchDto
//            var entities = await _LicenseRepository.GetFilteredAsync(searchDto);

//            // Filter by ApplicantId only and sort
//            var sortedApplicant = entities/*.Where(x => x.ApplicantId == searchDto.ApplicantId)*/
//                                          .OrderByDescending(x => x.ApplicantId)
//                                          .ToList();

//            // Map the filtered list to the DTO
//            var applicantDtos = _mapper.Map<List<LicenseDto>>(sortedApplicant);


//            return applicantDtos;


//            //var data = _mapper.Map<LicenseDto>(item);

//            //if (!string.IsNullOrEmpty(item.CreatedBy))
//            //{
//            //    var createdBy = await _userService.GetByUserName(item.CreatedBy);
//            //    if (createdBy != null)
//            //    {
//            //        data.RegistredFullName = $"{createdBy.FirstName} {createdBy.MiddleName} {createdBy.LastName}";
//            //    }
//            //    else
//            //    {
//            //        data.RegistredFullName = " ";
//            //    }
//            //}
//            //else
//            //{
//            //    data.RegistredFullName = " ";
//            //}

//            //if (!string.IsNullOrEmpty(item.ModifiedBy))
//            //{
//            //    var createdBy = await _userService.GetByUserName(item.ModifiedBy);
//            //    if (createdBy != null)
//            //    {
//            //        data.VerifiedByFullName = $"{createdBy.FirstName} {createdBy.MiddleName} {createdBy.LastName}";
//            //    }
//            //    else
//            //    {
//            //        data.VerifiedByFullName = "Unknown Modifier";
//            //    }
//            //}
//            //else
//            //{
//            //    data.VerifiedByFullName = "Unknown Modifier";
//            //}
//        }
//        public async Task<DriversInformationDto> GetDriversInfoAsync(LicenseInfoDto searchingDto)
//        {
//            // Fetch applicant data
//            var item = await _unitOfWork.ApplicantRepository.FirstOrDefaultAsync(
//                new BaseSpecification<Applicant>(v => v.ApplicantId == searchingDto.ApplicantId));

//            // Fetch licenses associated with the applicant
//            var licenses = await _unitOfWork.LicenseRepository.ListAsync(
//                new BaseSpecification<Domain.Models.LMS.DrivingLicense.License>(v => v.ApplicantId == searchingDto.ApplicantId));

//            // Fetch additional licenses associated with the given LicenseId
//            var addlicenses = await _unitOfWork.AdditionalLicenseRepository.ListAsync(
//                new BaseSpecification<Domain.Models.LMS.DrivingLicense.AdditionalLicense>(v => v.LicenseId == searchingDto.LicenseId));

//            // Collect the LicenseTypes associated with each license
//            var licenseTypes = new List<LicenseType>();
//            foreach (var license in licenses)
//            {
//                var licenseTypeList = await _unitOfWork.LicenseTypeRepository.ListAsync(
//                    new BaseSpecification<LicenseType>(v => v.LicenseTypeId == license.LicenseTypeId));
//                if (licenseTypeList != null && licenseTypeList.Any())
//                {
//                    licenseTypes.AddRange(licenseTypeList);
//                }
//            }

//            // If a specific LicenseId is provided, adjust the search for the license and applicant
//            if (searchingDto.LicenseId != 0)
//            {
//                var singleLicense = await _unitOfWork.LicenseRepository.FirstOrDefaultAsync(
//                    p => p.LicenseId == searchingDto.LicenseId);

//                if (singleLicense != null)
//                {
//                    item = await _unitOfWork.ApplicantRepository.FirstOrDefaultAsync(
//                        new BaseSpecification<Applicant>(v => v.ApplicantId == singleLicense.ApplicantId));
//                    addlicenses = await _unitOfWork.AdditionalLicenseRepository.ListAsync(
//                        new BaseSpecification<AdditionalLicense>(v => v.LicenseId == singleLicense.LicenseId));
//                }
//            }

//            // Fetch licenses again based on the applicant's ID
//            var licenseSpec = new BaseSpecification<Domain.Models.LMS.DrivingLicense.License>(
//                license => license.ApplicantId == item.ApplicantId);

//            var licensess = await _unitOfWork.LicenseRepository.ListAsync(licenseSpec);

//            // Mapping the data to the DTOs
//            var model = new DriversInformationDto
//            {
//                CurrentApplicant = _mapper.Map<ApplicantDto>(item),  // Map the Applicant to ApplicantDto
//                PreviousLicense = _mapper.Map<List<LicenseDto>>(licensess),  // Map List<License> to List<LicenseDto>
//                PreviousAdditionalLicenseTypes = _mapper.Map<List<AdditionalLicenseDto>>(addlicenses),  // Map List<AdditionalLicense> to List<AdditionalLicenseDto>
//            };

//            return model;
//        }
//    }
//}