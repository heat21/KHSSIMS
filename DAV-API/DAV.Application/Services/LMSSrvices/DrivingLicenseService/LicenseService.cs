using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.ApplicantServices;
using DAV.Application.Services.AuthServices;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using DAV.Domain.Specifications;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.ComponentModel;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
	public class LicenseService : ILicenseService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly ILicenseRepository _LicenseRepository;
		private readonly ILicenseInjunctionService _LicenseInjunctionService;
		private readonly IUserService _userService;

		public LicenseService(IUnitOfWork unitOfWork, IMapper mapper, ILicenseRepository LicenseRepository, ILicenseInjunctionService licenseInjunctionService, IUserService userService)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_LicenseRepository = LicenseRepository;
			_LicenseInjunctionService = licenseInjunctionService;
			_userService = userService;
		}


		public async Task<ResultMessageDto> Create(LicenseDto dto)
		{
			try
			{
				// Check uniqueness of the applicant based on the provided ApplicantId
				var isUnique = await IsRegistrationNumberUniqueAsync(dto.ApplicantId, dto.LicenseTypeId);

				if (!isUnique && dto.RegistrationType == RegistrationType.NewLicense)
				{
					return new ResultMessageDto
					{
						Message = "The same ApplicantId and LicenseTypeId already exists for this License Registration. Please choose a different one."
					};
				}

				// Check for uniqueness for TransferLicense
				if (dto.RegistrationType == RegistrationType.TransferLicense)
				{
					var existingEntity = await _unitOfWork.LicenseRepository
						.GetByPhoneNumberandOldLicenceandLicenaetypeAsync(dto.PhoneNumber, dto.OldLicenseNumber, dto.LicenseTypeId);

					if (existingEntity != null)
					{
						return new ResultMessageDto
						{
							Message = "A license with the same phone number, old license number, and license type already exists."
						};
					}
				}

				// Map the DTO to the License entity and set required properties
				var license = _mapper.Map<Domain.Models.LMS.DrivingLicense.License>(dto);
				license.CreatedDate = DateTime.UtcNow;

				// Set IsTransfer to false by default
				license.IsTransfered = false;

				// Set ExpirationDate for TransferLicense
				if (license.RegistrationType == RegistrationType.TransferLicense)
				{
					license.LastRenewalDate = license.CreatedDate.AddYears(4);
				}

				// Create the License entity
				await _unitOfWork.LicenseRepository.CreateAsync(license);

				// Handle TransferLicense registration type
				if (dto.RegistrationType == RegistrationType.TransferLicense|| dto.RegistrationType== RegistrationType.DefanceForce)
				{
					// Retrieve the Training Center
					var trainingCenter = await _unitOfWork.TrainingCenterRepository.GetByIdAsync(dto.TrainingCenterId);
					var licenseType = await _unitOfWork.LicenseTypeRepository.GetByIdAsync(dto.LicenseTypeId);
					var licenseLevel = await _unitOfWork.LicenseLevelRepository.GetByIdAsync(dto.LicenseLevelId ?? 0);

					if (trainingCenter == null)
					{
						return new ResultMessageDto { Message = "Training Center not found." };
					}

					// Create and populate the new Applicant
					var newApplicant = new Applicant
					{
						BirthPlace = string.Empty,
						FirstName = dto.FirstName,
						MiddleName = dto.MiddleName,
						LastName = dto.LastName,
						FirstNameEnglish = dto.FirstNameEnglish,
						MiddleNameEnglish = dto.MiddleNameEnglish,
						LastNameEnglish = dto.LastNameEnglish,
						BirthDate = dto.BirthDate,
						Gender = dto.Gender,
						CountryId = dto.CountryId,
						RegionId = dto.RegionId,
						ZoneId = dto.ZoneId,
						WeredaId = dto.WeredaId,
						KebeleId = dto.KebeleId,
						KebeleName = dto.KebeleName,
						LicenseLevelId = dto.LicenseLevelId ?? 0,
						LicenseTypeId = dto.LicenseTypeId,
						PhoneNumber = dto.PhoneNumber,
						Email = dto.Email,
						TrainingCenterId = dto.TrainingCenterId,

						// Required Applicant properties
						RegistrationDate = DateTime.UtcNow,
						LicenseType = licenseType,
						LicenseLevel = licenseLevel,
						TrainingCenter = trainingCenter,

						// Auditable properties
						CreatedBy = dto.CreatedBy,
						CreatedDate = DateTime.UtcNow
					};

					// Save the Applicant
					var createdApplicant = await _unitOfWork.ApplicantRepository.CreateAndGetAsync(newApplicant);

					// Update the License entity with the new ApplicantId
					license.ApplicantId = createdApplicant.ApplicantId;
					await _unitOfWork.LicenseRepository.UpdateAsync(license);

					// Check if the LastRenewalDate is expired
					if (dto.LastRenewalDate.HasValue)
					{
						var vehicleInjunctionReasonId = 2;
						var yearsSinceLastRenewal = (DateTime.Today - dto.LastRenewalDate.Value).TotalDays / 365.25;
						if (yearsSinceLastRenewal > 5)
						{
							var newInjunction = new LicenseInjunction
							{
								LicenseLevelId = dto.LicenseLevelId ?? 0,
								LicenseId = license.LicenseId,
								InjunctionStatus = StatusOfInjunction.Injunction,
								IsInjunctionApproved = true,
								CreatedBy = dto.CreatedBy,
								CreatedDate = DateTime.UtcNow,
								InjunctionDate = DateTime.Today,
								VehicleInjunctionReasonId = vehicleInjunctionReasonId,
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

							// Save the injunction
							await _unitOfWork.LicenseInjunctionRepository.CreateAsync(newInjunction);

							// Update the License entity to set IsInjunction to true
							license.IsInjuncted = true;
							await _unitOfWork.LicenseRepository.UpdateAsync(license);

							// Save changes to the database
							//await _unitOfWork.SaveChangesAsync();

							return new ResultMessageDto
							{
								IsSuccess = true,
								Message = "Item is created successfully. Note: The license has been marked as expired and an injunction has been issued."
							};
						}
					}
				}

				return new ResultMessageDto { IsSuccess = true, Message = "Item is created successfully." };
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error creating license: {ex.Message}");
				return new ResultMessageDto { Message = "An error occurred while creating the item." };
			}
		}

		public async Task<bool> IsTransferLicenseUniqueAsync(string? phoneNumber, string? fullName, int licenseTypeId, string? oldLicence)
		{
			try
			{
				// Check if any license matches the given conditions
				return !await _unitOfWork.LicenseRepository
					.AnyAsync(l => l.OldLicenseNumber == oldLicence &&
						l.PhoneNumber == phoneNumber &&
						l.LicenseTypeId == licenseTypeId &&
						(l.FirstName + " " + l.MiddleName + " " + l.LastName) == fullName
					);
			}
			catch (Exception ex)
			{
				// Log the exception for debugging purposes
				Console.WriteLine($"Error checking license uniqueness: {ex.Message}");
				throw; // Rethrow the exception to propagate the error
			}
		}

		public async Task<bool> IsRegistrationNumberUniqueAsync(int? applicantId, int licenseTypeId)
		{
			try
			{
				// Check if there is any applicant that matches the given ApplicantId
				// If ApplicantId is provided (i.e., it has a value), check for its existence in the repository.
				return applicantId.HasValue && !await _unitOfWork.LicenseRepository
					 .AnyAsync(applicant => applicant.ApplicantId == applicantId
										&& applicant.LicenseTypeId == licenseTypeId
					);
			}
			catch (Exception ex)
			{
				// Log the exception for debugging purposes
				Console.WriteLine($"Error checking registration number uniqueness: {ex.Message}");
				throw; // Rethrow the exception to handle it higher up in the call stack
			}
		}
		public async Task<IReadOnlyList<LicenseDto>> GetListS()
		{
			// Get the most recent records from the repository
			var recentApplicants = await _unitOfWork.LicenseRepository.GetMostRecent();

			// Map the entities to DTOs
			var list = _mapper.Map<IReadOnlyList<LicenseDto>>(recentApplicants);

			return list;
		}

		public async Task<ResultMessageDto> Delete(int id)
		{
			var ac = await _unitOfWork.LicenseRepository.GetByIdAsync(id);
			if (ac != null)
			{
				await _unitOfWork.LicenseRepository.DeleteAsync(ac);
			}

			return new ResultMessageDto { Message = "Item is deleted successfully", Id = id };
		}

		public async Task<ResultMessageDto> Edit(LicenseDto dto)
		{
			// Step 1: Retrieve the License entity
			var license = await _unitOfWork.LicenseRepository.GetByIdAsync(dto.LicenseId);
			if (license == null)
			{
				return new ResultMessageDto { Message = "License not found.", IsSuccess = false };
			}

			// Step 2: Check if the license is already transferred
			if (license.IsTransfered)
			{
				return new ResultMessageDto { Message = "This License is already transferred; editing is not allowed.", IsSuccess = false };
			}

			// Step 3: Retrieve LicenseInjunction based on LicenseId
			var licenseInjunction = await _unitOfWork.LicenseInjunctionRepository.GetByLicenseIdAsync(license.LicenseId);

			// Step 4: Check if there is an active injunction
			//if (licenseInjunction?.IsInjunctionApproved == true)
			//{
			//	return new ResultMessageDto { Message = "This License is currently under an approved injunction and cannot be updated.", IsSuccess = false };
			//}

			// Step 5: Map changes from DTO and update the license
			_mapper.Map(dto, license);
			await _unitOfWork.LicenseRepository.UpdateAsync(license);

			return new ResultMessageDto { Message = "License updated successfully.", Id = license.LicenseId, IsSuccess = true };
		}



		public async Task<ApiItemResponse<LicenseDto>> GetAll(Pageable pageable)
		{
			var items = await _LicenseRepository.GetPageable(pageable);
			bool isUpdated = false;

			foreach (var license in items.Content)
			{
				if (license.ExpirationDate.HasValue &&
					license.ExpirationDate.Value.AddYears(1) < DateTime.Now &&
					!license.IsInjuncted)
				{
					license.IsInjuncted = true;
					isUpdated = true;
				}
			}

			if (isUpdated)
			{
				//await _unitOfWork.SaveAsync();
			}

			var apiItemResponse = new ApiItemResponse<LicenseDto>
			{
				Data = _mapper.Map<List<LicenseDto>>(items.Content),
				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}


		public async Task<IReadOnlyList<LicenseDto>> GetList()
		{
			var entities = await _unitOfWork.LicenseRepository.GetAsync();
			bool isUpdated = false;

			foreach (var license in entities)
			{
				if (license.ExpirationDate.HasValue &&
					license.ExpirationDate.Value.AddYears(1) < DateTime.Now &&
					!license.IsInjuncted)
				{
					license.IsInjuncted = true;
					isUpdated = true;
				}
			}

			if (isUpdated)
			{
				//await _unitOfWork.Data.SaveChangesAsync();
				// Optional: log update
				Console.WriteLine("License injunctions updated in DB.");
			}

			var list = _mapper.Map<List<LicenseDto>>(entities);
			return list;
		}


		public async Task<ApiDetailResponse<LicenseDto>> GetById(int id)
		{
			var item = await _unitOfWork.LicenseRepository.GetByIdAsync(id);
			var apiItemResponse = new ApiDetailResponse<LicenseDto>
			{
				Data = _mapper.Map<LicenseDto>(item)
			};

			return apiItemResponse;
			var data = _mapper.Map<LicenseDto>(item);

			if (!string.IsNullOrEmpty(item.CreatedBy))
			{
				var createdBy = await _userService.GetByUserName(item.CreatedBy);
				if (createdBy != null)
				{
					data.RegistredFullName = $"{createdBy.FirstName} {createdBy.MiddleName} {createdBy.LastName}";
				}
				else
				{
					data.RegistredFullName = " ";
				}
			}
			else
			{
				data.RegistredFullName = " ";
			}

			if (!string.IsNullOrEmpty(item.ModifiedBy))
			{
				var createdBy = await _userService.GetByUserName(item.ModifiedBy);
				if (createdBy != null)
				{
					data.VerifiedByFullName = $"{createdBy.FirstName} {createdBy.MiddleName} {createdBy.LastName}";
				}
				else
				{
					data.VerifiedByFullName = "Unknown Modifier";
				}
			}
			else
			{
				data.VerifiedByFullName = "Unknown Modifier";
			}
		}


		public async Task<IReadOnlyList<LicenseDto>> GetListById(int id)
		{
			var list = new List<LicenseDto>();
			var item = await _unitOfWork.LicenseRepository.GetByIdAsync(id);

			if (item is not null)
			{
				var data = _mapper.Map<LicenseDto>(item);
				list.Add(data);
			}

			return list;
		}

		public async Task<ApiDetailResponse<LicenseDto>> GetByPaymentId(int id)
		{
			var spec = new BaseSpecification<Domain.Models.LMS.DrivingLicense.License>(u => u.PaymentOrderId == id);
			var item = await _unitOfWork.LicenseRepository.GetEntityWithSpec(spec);
			var apiItemResponse = new ApiDetailResponse<LicenseDto>
			{
				Data = _mapper.Map<LicenseDto>(item)
			};

			return apiItemResponse;
		}
		public async Task<ApiDetailResponse<LicenseDto>> GetByApplicantId(int id)
		{
			var spec = new BaseSpecification<Domain.Models.LMS.DrivingLicense.License>(u => u.ApplicantId == id);
			var item = await _unitOfWork.LicenseRepository.GetEntityWithSpec(spec);
			var apiItemResponse = new ApiDetailResponse<LicenseDto>
			{
				Data = _mapper.Map<LicenseDto>(item)
			};

			return apiItemResponse;
		}
		public async Task<List<LicenseDto>> GetFiltered(LicenseSearchDto searchDto)
		{
			// Directly fetch applicants based on the ApplicantId from the searchDto
			var entities = await _LicenseRepository.GetFilteredAsync(searchDto);

			// Filter by ApplicantId only and sort
			var sortedApplicant = entities/*.Where(x => x.ApplicantId == searchDto.ApplicantId)*/
										  .OrderByDescending(x => x.ApplicantId)
										  .ToList();

			// Map the filtered list to the DTO
			var applicantDtos = _mapper.Map<List<LicenseDto>>(sortedApplicant);


			return applicantDtos;


			//var data = _mapper.Map<LicenseDto>(item);

			//if (!string.IsNullOrEmpty(item.CreatedBy))
			//{
			//    var createdBy = await _userService.GetByUserName(item.CreatedBy);
			//    if (createdBy != null)
			//    {
			//        data.RegistredFullName = $"{createdBy.FirstName} {createdBy.MiddleName} {createdBy.LastName}";
			//    }
			//    else
			//    {
			//        data.RegistredFullName = " ";
			//    }
			//}
			//else
			//{
			//    data.RegistredFullName = " ";
			//}

			//if (!string.IsNullOrEmpty(item.ModifiedBy))
			//{
			//    var createdBy = await _userService.GetByUserName(item.ModifiedBy);
			//    if (createdBy != null)
			//    {
			//        data.VerifiedByFullName = $"{createdBy.FirstName} {createdBy.MiddleName} {createdBy.LastName}";
			//    }
			//    else
			//    {
			//        data.VerifiedByFullName = "Unknown Modifier";
			//    }
			//}
			//else
			//{
			//    data.VerifiedByFullName = "Unknown Modifier";
			//}
		}
		public async Task<DriversInformationDto> GetDriversInfoAsync(LicenseInfoDto searchingDto)
		{
			// Initialize variables to store results
			Applicant applicant = null;
			List<Domain.Models.LMS.DrivingLicense.License> licenses = new List<Domain.Models.LMS.DrivingLicense.License>();
			List<AdditionalLicense> additionalLicenses = new List<AdditionalLicense>();
			List<LicenseType> licenseTypes = new List<LicenseType>();

			// Fetch applicant data if ApplicantId is provided
			if (searchingDto.ApplicantId != 0)
			{
				applicant = await _unitOfWork.ApplicantRepository.FirstOrDefaultAsync(
					new BaseSpecification<Applicant>(v => v.ApplicantId == searchingDto.ApplicantId));

				if (applicant != null)
				{
					// Fetch licenses associated with the applicant
					licenses = (List<Domain.Models.LMS.DrivingLicense.License>)await _unitOfWork.LicenseRepository.ListAsync(
						new BaseSpecification<Domain.Models.LMS.DrivingLicense.License>(v => v.ApplicantId == applicant.ApplicantId));

					// Collect the LicenseTypes associated with each license
					foreach (var license in licenses)
					{
						var licenseTypeList = await _unitOfWork.LicenseTypeRepository.ListAsync(
							new BaseSpecification<LicenseType>(v => v.LicenseTypeId == license.LicenseTypeId));
						if (licenseTypeList != null && licenseTypeList.Any())
						{
							licenseTypes.AddRange(licenseTypeList);
						}
					}
				}
			}

			// Fetch additional licenses associated with the given LicenseId if provided
			if (searchingDto.LicenseId != 0)
			{
				additionalLicenses = (List<AdditionalLicense>)await _unitOfWork.AdditionalLicenseRepository.ListAsync(
					new BaseSpecification<Domain.Models.LMS.DrivingLicense.AdditionalLicense>(v => v.LicenseId == searchingDto.LicenseId));

				// If LicenseId is provided, fetch the corresponding license and applicant
				var singleLicense = await _unitOfWork.LicenseRepository.FirstOrDefaultAsync(
					p => p.LicenseId == searchingDto.LicenseId);

				if (singleLicense != null)
				{
					applicant = await _unitOfWork.ApplicantRepository.FirstOrDefaultAsync(
						new BaseSpecification<Applicant>(v => v.ApplicantId == singleLicense.ApplicantId));

					// Fetch licenses associated with the applicant
					licenses = (List<Domain.Models.LMS.DrivingLicense.License>)await _unitOfWork.LicenseRepository.ListAsync(
						new BaseSpecification<Domain.Models.LMS.DrivingLicense.License>(v => v.ApplicantId == singleLicense.ApplicantId));
				}
			}

			// Mapping the data to the DTOs
			var model = new DriversInformationDto
			{
				CurrentApplicant = _mapper.Map<ApplicantDto>(applicant),  // Map the Applicant to ApplicantDto
				PreviousLicense = _mapper.Map<List<LicenseDto>>(licenses),  // Map List<License> to List<LicenseDto>
				PreviousAdditionalLicenseTypes = _mapper.Map<List<AdditionalLicenseDto>>(additionalLicenses),  // Map List<AdditionalLicense> to List<AdditionalLicenseDto>
			};

			return model;
		}
	}
}
