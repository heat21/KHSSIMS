using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Models.VMS;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Specifications;
using System.Text.Json;
using FuzzySharp;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
namespace DAV.Application.Services.VMSServices
{
    public class VehicleRegistrationService : IVehicleRegistrationService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IVehicleRegistrationRepository _vehicleRegistrationRepository;
		private readonly IVehicleTransferOutService _TransferService;
		private readonly IVehicleInspectionService _inspectionService;
		private readonly IPlateNumberIssuanceService _issuanceService;
		//private readonly IVehicleRegistrationService _registrationService;

		public VehicleRegistrationService(IUnitOfWork unitOfWork, IMapper mapper, IVehicleRegistrationRepository vehicleRegistrationRepository, IVehicleTransferOutService TransferService, IVehicleInspectionService InspectionService, IPlateNumberIssuanceService issuanceService)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_vehicleRegistrationRepository = vehicleRegistrationRepository;
            _TransferService = TransferService;
            _inspectionService = InspectionService;
            _issuanceService = issuanceService;
           // _registrationService = registrationService;


        }


        public async Task<ResultMessageDto> Create(VehicleRegistrationDto dto)
        {
            // Check for uniqueness of EngineNumber and ChassisNumber
            var existingEntity = await _unitOfWork.VehicleRegistrationRepository
    .GetByEngineNumberOrChassisNumberAsync(dto.EngineNumber, dto.ChassisNumber);

            if (existingEntity != null)
            {
                if (existingEntity.IsTransfered.GetValueOrDefault())
                {
                    return new ResultMessageDto
                    {
                        Message = $"እዛ መኪና እዚኣ ናብ  {existingEntity.TransferTo} ብዕለት {existingEntity.TransferedDate}  ተዛዊራ እያ .",
                        Id = 0 // Or some other value indicating failure
                    };
                }
                else if(existingEntity.IsElectricVehicle ==false)
                {
                    return new ResultMessageDto
                    {
                        Message = "A vehicle with the same Engine Number or Chassis Number already exists.",
                        Id = 0 // Or some other value indicating failure
                    };
                }
            }






            var entity = _mapper.Map<VehicleRegistration>(dto);

            var createdEntity = await _unitOfWork.VehicleRegistrationRepository.CreateAndGetAsync(entity);
           

            createdEntity.ServiceNumber = createdEntity.VehicleRegistrationId.ToString();

            await _unitOfWork.VehicleRegistrationRepository.UpdateAsync(createdEntity);

            return new ResultMessageDto
            {
                Message = $"Item is created successfully. Your Vehicle Registration number is {createdEntity.VehicleRegistrationId:D7}",
                Id = createdEntity.VehicleRegistrationId
            };
        }



        public async Task<ResultMessageDto> Delete(int id)
		{
			var ac = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(id);

			if (ac != null)
			{
				await _unitOfWork.VehicleRegistrationRepository.DeleteAsync(ac);
			}
			return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
		}

		//public async Task<ResultMessageDto> Edit(VehicleRegistrationDto dto)
		//{
		//    // Check for existing vehicle with the same engine or chassis number, but ignore the current record being updated
		//    var existingEntity = await _unitOfWork.VehicleRegistrationRepository
		//        .GetByEngineNumberOrChassisNumberAsync(dto.EngineNumber, dto.ChassisNumber);

		//    if (existingEntity != null && existingEntity.VehicleRegistrationId != dto.VehicleRegistrationId)
		//    {
		//        // If a record with the same EngineNumber or ChassisNumber exists (and it's not the current one), return an error
		//        return new ResultMessageDto
		//        {
		//            Message = "A vehicle with the same Engine Number or Chassis Number already exists.",
		//            Id = 0 // Indicating failure
		//        };
		//    }

		//    var ac = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(dto.VehicleRegistrationId);

		//    if (ac != null)
		//    {
		//        _mapper.Map(dto, ac); // Map the DTO to the existing entity
		//        await _unitOfWork.VehicleRegistrationRepository.UpdateAsync(ac); // Update the entity in the database
		//    }

		//    return new ResultMessageDto { Message = "Item is updated successfully", Id = ac.VehicleRegistrationId };
		//}

		public async Task<ResultMessageDto> Edit(VehicleRegistrationDto dto)
		{
			var pnr = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(dto.VehicleRegistrationId);

			if (pnr == null)
			{
				return new ResultMessageDto { IsSuccess = false, Message = "Vehicle registration not found." };
			}

			try
			{
				_mapper.Map(dto, pnr);
				await _unitOfWork.VehicleRegistrationRepository.UpdateAsync(pnr);


				

				var vehicleInspection = await _unitOfWork.VehicleInspectionRepository.GetByVehicleRegistrationIdAsync(pnr.VehicleRegistrationId);
				if (vehicleInspection != null)
				{
					vehicleInspection.ChassisNumber = pnr.ChassisNumber;
					vehicleInspection.EngineNumber = pnr.EngineNumber;
					await _unitOfWork.VehicleInspectionRepository.UpdateAsync(vehicleInspection);
				}

				// Save transfer details if IsTransfered is true
				if (dto.IsTransfered == true)
				{
					var transferDto = new VehicleTransferOutDto
					{
						ExamPlaceId = dto.ExamPlaceId,
						IsTransfered = dto.IsTransfered,
						TransferedReason = dto.TransferedReason,
						CreatedBy = dto.CreatedBy,
						RegionId = dto.RegionId,
						ZoneId = dto.ZoneId,
						CountryId= dto.CountryId,
						WeredaId = dto.WeredaId,
						TransferedDate = dto.TransferedDate,
						VehicleRegistrationId= dto.VehicleRegistrationId
					};

					Console.WriteLine($"Transfer DTO: {JsonSerializer.Serialize(transferDto)}");

					var result = await _TransferService.Create(transferDto);
					if (!result.IsSuccess)
					{
						return new ResultMessageDto { Message = "Error saving transfer details", Id = pnr.VehicleRegistrationId };
					}
				}

				return new ResultMessageDto { IsSuccess = true, Message = "Updated successfully", Id = pnr.VehicleRegistrationId };
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error: {ex.Message}");
				return new ResultMessageDto { IsSuccess = false, Message = "An error occurred during update.", Id = pnr.VehicleRegistrationId };
			}
		}


		

		public async Task<ApiItemResponse<VehicleRegistrationDto>> GetAll(Pageable pageable)
		{

			var items = await _vehicleRegistrationRepository.GetPageable(pageable);

			var apiItemResponse = new ApiItemResponse<VehicleRegistrationDto>
			{
				Data = _mapper.Map<List<VehicleRegistrationDto>>(items.Content),

				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}




        public async Task<IReadOnlyList<VehicleRegistrationDto>> GetListS()
        {
            var recentVehicleRegistrations = await _unitOfWork.VehicleRegistrationRepository.GetMostRecent();

            var list = _mapper.Map<IReadOnlyList<VehicleRegistrationDto>>(recentVehicleRegistrations);

            return list;
        }
        public async Task<IReadOnlyList<VehicleRegistrationDto>> GetByVehicleRegistrationIdEntrydateLessThanOneYearAsync(int registraionid)
        {
            // Fetch vehicle registrations from the repository
            var recentVehicleRegistrations = await _unitOfWork.VehicleRegistrationRepository.GetByVehicleRegistrationIdAsync(registraionid);

            // Map to DTOs
            var list = _mapper.Map<IReadOnlyList<VehicleRegistrationDto>>(recentVehicleRegistrations);

            return list;
        }


        public async Task<IReadOnlyList<VehicleRegistrationDto>> GetList()
        {
            var list = _mapper.Map<List<VehicleRegistrationDto>>(await _unitOfWork.VehicleRegistrationRepository.GetAsync());
            return list;
        }
        public async Task<ApiDetailResponse<VehicleRegistrationDto>> GetById(int id)
		{
			var item = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(id);

			var apiItemResponse = new ApiDetailResponse<VehicleRegistrationDto>
			{
				Data = _mapper.Map<VehicleRegistrationDto>(item)
			};

			return apiItemResponse;
		}
		public async Task<IReadOnlyList<VehicleRegistrationDto>> GetListById(int id)
		{
			var list = new List<VehicleRegistrationDto>();

			var item = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(id);
            if (item is not null && (item.IsTransfered == false || item.IsTransfered == null))
            {
				var data = _mapper.Map<VehicleRegistrationDto>(item);
				list.Add(data);
			}
			return list;
		}
        public async Task<IReadOnlyList<VehicleRegistrationDto>> GetByMajorId(int id)
        { 
            // Use the injected IVehicleRegistrationRepository to get the vehicle registrations
            var majorCodes = await _vehicleRegistrationRepository.GetAsync();
            var sortedCodes = majorCodes.AsQueryable().Where(x => x.MajorId == id);
            return _mapper.Map<IReadOnlyList<VehicleRegistrationDto>>(sortedCodes);
        }

        public async Task<IReadOnlyList<VehicleRegistrationDto>> GetByVehicleRegistrationIdAsync(int vehicleRegistrationId)
        {  
            var relatedInspections = (await _vehicleRegistrationRepository.GetAsync())
                .Where(i => i.VehicleRegistrationId == vehicleRegistrationId)
                .ToList()
                .AsQueryable();
            return _mapper.Map<IReadOnlyList<VehicleRegistrationDto>>(relatedInspections);
        }

		private string NormalizeName(string name)
		{
			return string.IsNullOrWhiteSpace(name)
				? string.Empty
				: string.Join(" ", name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
					   .Trim()
					   .ToLowerInvariant(); // Converts to lowercase for case-insensitive comparison
		}
		public async Task<VehicleInformationDto> GetVehicleInfoAsync(VehicleRegistrationSearchDto searchingDto)
        {
            bool foundAny = false;
            var item = await _unitOfWork.VehicleRegistrationRepository.FirstOrDefaultAsync(
     new BaseSpecification<VehicleRegistration>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));

            var owner = await _unitOfWork.OwnerRepository.ListAsync(
                new BaseSpecification<Owner>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));

            var inspection = await _unitOfWork.VehicleInspectionRepository.ListAsync(
                new BaseSpecification<VehicleInspection>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));

            var plate = await _unitOfWork.PlateNumberIssuanceRepository.ListAsync(
                new BaseSpecification<PlateNumberIssuance>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));
            var Annualinspection = await _unitOfWork.AnnualInspectionRepository.ListAsync(
                new BaseSpecification<AnnualInspection>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));
            var transferhistory = await _unitOfWork.VehicleTransferOutRepository.ListAsync(
                new BaseSpecification<VehicleTransferOut>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));

            var injunction = await _unitOfWork.VehicleInjunctionRepository.ListAsync(
    new BaseSpecification<VehicleInjunction>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));
            var majors = await _unitOfWork.MajorRepository.ListAsync(new BaseSpecification<Major>(m => true));

            // Step 2: Get MajorId dynamically based on MajorCode
           
            if (searchingDto.VehicleRegistrationId != 0)
            {
                foundAny = true;
                item = await _unitOfWork.VehicleRegistrationRepository.FirstOrDefaultAsync(
                    new BaseSpecification<VehicleRegistration>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));
            }

            if (!string.IsNullOrEmpty(searchingDto.PlateNumber) && !string.IsNullOrEmpty(searchingDto.MajorCode))
            {
                // Normalize and validate the MajorCode
                var normalizedCode = (searchingDto.MajorCode ?? string.Empty).Trim().ToLowerInvariant();
                var selectedMajor = majors.FirstOrDefault(m =>
                    (m.MajorCode ?? string.Empty).Trim().ToLowerInvariant() == normalizedCode);

                if (selectedMajor == null)
                {
                    throw new InvalidOperationException($"No Major found with the code {searchingDto.MajorCode}");
                }

                int majorId = selectedMajor.MajorId;

                // Fetch the PlateNumberIssuance where PlateNumber matches and MajorId aligns
                var singlePlate = await _unitOfWork.PlateNumberIssuanceRepository.FirstOrDefaultAsync(
                    new BaseSpecification<PlateNumberIssuance>(p =>
                        p.PlateNumber == searchingDto.PlateNumber && p.MajorId == majorId));

                if (singlePlate != null)
                {
                    foundAny = true;
                    // Fetch related records based on VehicleRegistrationId
                    item = await _unitOfWork.VehicleRegistrationRepository.FirstOrDefaultAsync(
                        new BaseSpecification<VehicleRegistration>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));

                    owner = await _unitOfWork.OwnerRepository.ListAsync(
                        new BaseSpecification<Owner>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));

                    inspection = await _unitOfWork.VehicleInspectionRepository.ListAsync(
                        new BaseSpecification<VehicleInspection>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));

                    plate = await _unitOfWork.PlateNumberIssuanceRepository.ListAsync(
                        new BaseSpecification<PlateNumberIssuance>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));

                    Annualinspection = await _unitOfWork.AnnualInspectionRepository.ListAsync(
                        new BaseSpecification<AnnualInspection>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));

                    injunction = await _unitOfWork.VehicleInjunctionRepository.ListAsync(
                        new BaseSpecification<VehicleInjunction>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));
                    transferhistory = await _unitOfWork.VehicleTransferOutRepository.ListAsync(
                       new BaseSpecification<VehicleTransferOut>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));
                }
            }
            List<PlateNumberIssuance> matchingPlates = new();

            if (!string.IsNullOrEmpty(searchingDto.FullPlateNumber))
            {
                // Normalize search term
                var normalizedSearchPlate = NormalizeName(searchingDto.FullPlateNumber);
                Console.WriteLine($"Normalized search term: {normalizedSearchPlate}");

                // Fetch plate numbers
                matchingPlates = (await _unitOfWork.PlateNumberIssuanceRepository.ListAsync(
                    new BaseSpecification<PlateNumberIssuance>(p => !string.IsNullOrEmpty(p.FullPlateNumber))))
                    .AsEnumerable() // Switch to client-side filtering
                    .Where(p => NormalizeName(p.FullPlateNumber) == normalizedSearchPlate)
                    .ToList();

                if (matchingPlates.Any())
                {
                    var singlePlate = matchingPlates.FirstOrDefault();

                    if (singlePlate != null)
                    {
                        foundAny = true;

                        item = await _unitOfWork.VehicleRegistrationRepository.FirstOrDefaultAsync(
                            new BaseSpecification<VehicleRegistration>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));

                        owner = await _unitOfWork.OwnerRepository.ListAsync(
                            new BaseSpecification<Owner>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));

                        inspection = await _unitOfWork.VehicleInspectionRepository.ListAsync(
                            new BaseSpecification<VehicleInspection>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));

                        plate = await _unitOfWork.PlateNumberIssuanceRepository.ListAsync(
                            new BaseSpecification<PlateNumberIssuance>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));

                        Annualinspection = await _unitOfWork.AnnualInspectionRepository.ListAsync(
                            new BaseSpecification<AnnualInspection>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));

                        injunction = await _unitOfWork.VehicleInjunctionRepository.ListAsync(
                            new BaseSpecification<VehicleInjunction>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));
                        transferhistory = await _unitOfWork.VehicleTransferOutRepository.ListAsync(
                        new BaseSpecification<VehicleTransferOut>(v => v.VehicleRegistrationId == singlePlate.VehicleRegistrationId));
                    }
                }
            }



            if (!string.IsNullOrEmpty(searchingDto.FullName))
            {
                // Normalize the search term
                var normalizedSearchFullName = NormalizeName(searchingDto.FullName);

                // Fetch and map the list of owners
                var list = _mapper.Map<List<OwnerDto>>(await _unitOfWork.OwnerRepository.GetAsync());

                // Apply filtering with fuzzy matching
                var filteredOwners = list
                    .Select(p => new
                    {
                        Owner = p,
                        SimilarityScore = GetSimilarityScore(
                            p.OwnerType == Dtos.Settings.OwnerType.Individual ? NormalizeName($"{p.FristName} {p.MiddleName} {p.LastName}") :
                            p.OwnerType == Dtos.Settings.OwnerType.Government ? NormalizeName(p.GovernmentBodyOwnerName) :
                            p.OwnerType == Dtos.Settings.OwnerType.Company ? NormalizeName(p.OrganizationName) :
                            p.OwnerType == Dtos.Settings.OwnerType.Group ? NormalizeName(p.GroupName) : "",
                            normalizedSearchFullName
                        )
                    })
                    .Where(x => x.SimilarityScore > 0) // Keep only matches with a positive similarity score
                    .OrderByDescending(x => x.SimilarityScore) // Sort by the highest similarity
                    .ToList();

                var singleOwner = filteredOwners.FirstOrDefault()?.Owner;

                if (singleOwner != null)
                {
                    foundAny = true;
                    item = await _unitOfWork.VehicleRegistrationRepository.FirstOrDefaultAsync(
                        new BaseSpecification<VehicleRegistration>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));

                    owner = await _unitOfWork.OwnerRepository.ListAsync(
                        new BaseSpecification<Owner>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));

                    inspection = await _unitOfWork.VehicleInspectionRepository.ListAsync(
                        new BaseSpecification<VehicleInspection>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));

                    plate = await _unitOfWork.PlateNumberIssuanceRepository.ListAsync(
                        new BaseSpecification<PlateNumberIssuance>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));

                    Annualinspection = await _unitOfWork.AnnualInspectionRepository.ListAsync(
                        new BaseSpecification<AnnualInspection>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));

                    injunction = await _unitOfWork.VehicleInjunctionRepository.ListAsync(
                        new BaseSpecification<VehicleInjunction>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));
                    transferhistory = await _unitOfWork.VehicleTransferOutRepository.ListAsync(
                        new BaseSpecification<VehicleTransferOut>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));
                }
            }

            if (!string.IsNullOrEmpty(searchingDto.PhoneNumber))
            {
                // Extract the last 9 digits from the input phone number
                var lastNineDigits = searchingDto.PhoneNumber.Length > 9
                    ? searchingDto.PhoneNumber.Substring(searchingDto.PhoneNumber.Length - 9)
                    : searchingDto.PhoneNumber;

                // Fetch and map the list of owners
                var singleOwner = await _unitOfWork.OwnerRepository.FirstOrDefaultAsync(
                    new BaseSpecification<Owner>(p => p.PhoneNumber != null &&
                                                      p.PhoneNumber.Length >= 9 &&
                                                      p.PhoneNumber.Substring(p.PhoneNumber.Length - 9) == lastNineDigits));

                if (singleOwner != null)
                {
                    foundAny = true;
                    item = await _unitOfWork.VehicleRegistrationRepository.FirstOrDefaultAsync(
                        new BaseSpecification<VehicleRegistration>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));

                    owner = await _unitOfWork.OwnerRepository.ListAsync(
                        new BaseSpecification<Owner>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));

                    inspection = await _unitOfWork.VehicleInspectionRepository.ListAsync(
                        new BaseSpecification<VehicleInspection>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));

                    plate = await _unitOfWork.PlateNumberIssuanceRepository.ListAsync(
                        new BaseSpecification<PlateNumberIssuance>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));

                    Annualinspection = await _unitOfWork.AnnualInspectionRepository.ListAsync(
                        new BaseSpecification<AnnualInspection>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));

                    injunction = await _unitOfWork.VehicleInjunctionRepository.ListAsync(
                        new BaseSpecification<VehicleInjunction>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));
                    transferhistory = await _unitOfWork.VehicleTransferOutRepository.ListAsync(
                        new BaseSpecification<VehicleTransferOut>(v => v.VehicleRegistrationId == singleOwner.VehicleRegistrationId));
                }
            }


            if (!string.IsNullOrEmpty(searchingDto.ChassisNumber) ||
    !string.IsNullOrEmpty(searchingDto.EngineNumber) ||
    !string.IsNullOrEmpty(searchingDto.OldPlateNumber))
            {
                var items = await _unitOfWork.VehicleRegistrationRepository
                    .FirstOrDefaultAsync(new BaseSpecification<VehicleRegistration>(p =>
                        (!string.IsNullOrEmpty(searchingDto.ChassisNumber) &&
                         p.ChassisNumber.ToLower() == searchingDto.ChassisNumber.ToLower()) ||

                        (!string.IsNullOrEmpty(searchingDto.EngineNumber) &&
                         p.EngineNumber.ToLower() == searchingDto.EngineNumber.ToLower()) ||

                        (!string.IsNullOrEmpty(searchingDto.OldPlateNumber) &&
                         p.OldPlateNumber.ToLower() == searchingDto.OldPlateNumber.ToLower())
                    ));

           



            if (items != null)
                {
                    foundAny = true;
                    plate = await _unitOfWork.PlateNumberIssuanceRepository.ListAsync(
                        new BaseSpecification<PlateNumberIssuance>(v => v.VehicleRegistrationId == items.VehicleRegistrationId));

                    owner = await _unitOfWork.OwnerRepository.ListAsync(
                        new BaseSpecification<Owner>(v => v.VehicleRegistrationId == items.VehicleRegistrationId));

                    inspection = await _unitOfWork.VehicleInspectionRepository.ListAsync(
                        new BaseSpecification<VehicleInspection>(v => v.VehicleRegistrationId == items.VehicleRegistrationId));
					item = await _unitOfWork.VehicleRegistrationRepository.FirstOrDefaultAsync(
	new BaseSpecification<VehicleRegistration>(v => v.VehicleRegistrationId == items.VehicleRegistrationId));

                    Annualinspection = await _unitOfWork.AnnualInspectionRepository.ListAsync(
new BaseSpecification<AnnualInspection>(v => v.VehicleRegistrationId == items.VehicleRegistrationId));
                    transferhistory = await _unitOfWork.VehicleTransferOutRepository.ListAsync(
                        new BaseSpecification<VehicleTransferOut>(v => v.VehicleRegistrationId == items.VehicleRegistrationId));

                    injunction = await _unitOfWork.VehicleInjunctionRepository.ListAsync(
new BaseSpecification<VehicleInjunction>(v => v.VehicleRegistrationId == items.VehicleRegistrationId));

                }
            }

           if (!foundAny)
    {
        throw new InvalidOperationException("No results found for the given search criteria.");
    }

    


            var ownerSpec = new BaseSpecification<Owner>(owner =>
			owner.VehicleRegistrationId == item.VehicleRegistrationId);

			//	owner.VehicleRegistrationId == item.VehicleRegistrationId &&
			//	(
			//		string.IsNullOrEmpty(searchingDto.FullName) ||
			//		(
			//			((Dtos.Settings.OwnerType)owner.OwnerType == Dtos.Settings.OwnerType.Individual &&
			//			 (owner.FristName + " " + owner.MiddleName + " " + owner.LastName).Contains(searchingDto.FullName, StringComparison.OrdinalIgnoreCase)) ||
			//			((Dtos.Settings.OwnerType)owner.OwnerType == Dtos.Settings.OwnerType.Government &&
			//			 owner.GovernmentBodyOwnerName.Contains(searchingDto.FullName, StringComparison.OrdinalIgnoreCase)) ||
			//			((Dtos.Settings.OwnerType)owner.OwnerType == Dtos.Settings.OwnerType.Company &&
			//			 owner.OrganizationName.Contains(searchingDto.FullName, StringComparison.OrdinalIgnoreCase)) ||
			//			((Dtos.Settings.OwnerType)owner.OwnerType == Dtos.Settings.OwnerType.Group &&
			//			 owner.GroupName.Contains(searchingDto.FullName, StringComparison.OrdinalIgnoreCase))
			//		)
			//	)
			//);

			var owners = await _unitOfWork.OwnerRepository.ListAsync(ownerSpec);


			var plateSpec = new BaseSpecification<PlateNumberIssuance>(plate =>
                plate.VehicleRegistrationId == item.VehicleRegistrationId &&
                (string.IsNullOrEmpty(searchingDto.PlateNumber) || plate.PlateNumber == searchingDto.PlateNumber));
            var plates = await _unitOfWork.PlateNumberIssuanceRepository.ListAsync(plateSpec);

            var inspectionSpec = new BaseSpecification<VehicleInspection>(inspection =>
                inspection.VehicleRegistrationId == item.VehicleRegistrationId);
            var inspections = await _unitOfWork.VehicleInspectionRepository.ListAsync(inspectionSpec);

            var thetansferhistrory = new BaseSpecification<VehicleTransferOut>(transferhistory =>
                transferhistory.VehicleRegistrationId == item.VehicleRegistrationId);
            var tansferhistrories = await _unitOfWork.VehicleTransferOutRepository.ListAsync(thetansferhistrory);
            var AnnualinspectionSpec = new BaseSpecification<AnnualInspection>(Annualinspection =>
                Annualinspection.VehicleRegistrationId == item.VehicleRegistrationId);
            var Annualinspections = await _unitOfWork.AnnualInspectionRepository.ListAsync(AnnualinspectionSpec);

            var injunctionSpec = new BaseSpecification<VehicleInjunction>(injunction =>
    injunction.VehicleRegistrationId == item.VehicleRegistrationId);
            var injunctions = await _unitOfWork.VehicleInjunctionRepository.ListAsync(injunctionSpec);

            var activeOwnerWithMaxId = owners.Where(o => o.IsActive).MaxBy(o => o.OwnerId);
            var latestPlate = plates.MaxBy(p => p.PlateNumberIssuanceId);
            var latestInspection = inspections.MaxBy(i => i.VehicleInspectionId);
            var latestAnnualInspection = Annualinspections.MaxBy(i => i.AnnualInspectionId);
var latestInjunction = injunctions
    .Where(i => i.IsInjunctionApproved == true) // Filter for approved injunctions
    .MaxBy(i => i.VehicleInjunctionId); // Find the one with the highest ID

            var previousOwners = owners.Where(o => o.OwnerId != activeOwnerWithMaxId?.OwnerId).ToList();
            var previousPlates = plates.Where(p => p.PlateNumberIssuanceId != latestPlate?.PlateNumberIssuanceId).ToList();
            var previousInspections = inspections.Where(i => i.VehicleInspectionId != latestInspection?.VehicleInspectionId).ToList();
            var previousAnnualInspections = Annualinspections.Where(i => i.AnnualInspectionId != latestAnnualInspection?.AnnualInspectionId).ToList();
            var previousinjunctions = injunctions.Where(i => i.VehicleInjunctionId != latestInjunction?.VehicleInjunctionId).ToList();

            // Step 4: Map results to DTO
            var model = new VehicleInformationDto
            {
                VehicleRegistration = _mapper.Map<VehicleRegistrationDto>(item),
                CurrentOwner = _mapper.Map<OwnerDto>(activeOwnerWithMaxId),
                PreviousOwners = _mapper.Map<List<OwnerDto>>(previousOwners),
                CurrentPlate = _mapper.Map<PlateNumberIssuanceDto>(latestPlate),
                PreviousPlates = _mapper.Map<List<PlateNumberIssuanceDto>>(previousPlates),
                CurrentInspection = _mapper.Map<VehicleInspectionDto>(latestInspection),
                PreviousInspections = _mapper.Map<List<VehicleInspectionDto>>(previousInspections),
               CurrentAnnualInspection = _mapper.Map<AnnualInspectionDto>(latestAnnualInspection),
                PreviousAnnualInspections = _mapper.Map<List<AnnualInspectionDto>>(previousAnnualInspections),
                CurrentInjunction = _mapper.Map<VehicleInjunctionDto>(latestInjunction),
                PreviousInjunctions = _mapper.Map<List<VehicleInjunctionDto>>(previousinjunctions),
                TansferHistory = _mapper.Map<List<VehicleTransferOutDto>>(tansferhistrories),


            };

            return model;
        }




        public async Task<VehicleInformationDto> GetOwnerInfoAsync(VehicleRegistrationSearchDto searchingDto)
        {
            // Fetch initial vehicle registration data
            var item = await _unitOfWork.VehicleRegistrationRepository.ListAsync(
                new BaseSpecification<VehicleRegistration>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));

            // Fetch associated owners and plates
            var owners = await _unitOfWork.OwnerRepository.ListAsync(
                new BaseSpecification<Owner>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));

            var plates = await _unitOfWork.PlateNumberIssuanceRepository.ListAsync(
                new BaseSpecification<PlateNumberIssuance>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));
            var inspection = await _unitOfWork.VehicleInspectionRepository.ListAsync(
                new BaseSpecification<VehicleInspection>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));

            var plate = await _unitOfWork.PlateNumberIssuanceRepository.ListAsync(
                new BaseSpecification<PlateNumberIssuance>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));
            var Annualinspection = await _unitOfWork.AnnualInspectionRepository.ListAsync(
                new BaseSpecification<AnnualInspection>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));

            var injunction = await _unitOfWork.VehicleInjunctionRepository.ListAsync(
    new BaseSpecification<VehicleInjunction>(v => v.VehicleRegistrationId == searchingDto.VehicleRegistrationId));

            List<Owner> matchingOwners = new();

            if (!string.IsNullOrEmpty(searchingDto.FullName))
            {
                // Normalize search term
                var normalizedSearchFullName = NormalizeName(searchingDto.FullName);
                Console.WriteLine($"Normalized search term: {normalizedSearchFullName}");

                // Fetch all active owners
                var allOwners = await _unitOfWork.OwnerRepository.ListAsync(
                    new BaseSpecification<Owner>(o => o.IsActive));

                // Find exact matches first
                var exactMatches = allOwners
                    .Where(o =>
                        (int)o.OwnerType == (int)Dtos.Settings.OwnerType.Individual &&
                        NormalizeName($"{o.FristName} {o.MiddleName} {o.LastName}") == normalizedSearchFullName ||
                        (int)o.OwnerType == (int)Dtos.Settings.OwnerType.Government &&
                        NormalizeName(o.GovernmentBodyOwnerName) == normalizedSearchFullName ||
                        (int)o.OwnerType == (int)Dtos.Settings.OwnerType.Company &&
                        NormalizeName(o.OrganizationName) == normalizedSearchFullName ||
                        (int)o.OwnerType == (int)Dtos.Settings.OwnerType.Group &&
                        NormalizeName(o.GroupName) == normalizedSearchFullName
                    ).ToList();

                // If no exact matches, use fuzzy matching with a stricter threshold
                if (!exactMatches.Any())
                {
                    matchingOwners = allOwners
                        .Where(o =>
                            (int)o.OwnerType == (int)Dtos.Settings.OwnerType.Individual &&
                            GetSimilarityScore(NormalizeName($"{o.FristName} {o.MiddleName} {o.LastName}"), normalizedSearchFullName) > 85 ||
                            (int)o.OwnerType == (int)Dtos.Settings.OwnerType.Government &&
                            GetSimilarityScore(NormalizeName(o.GovernmentBodyOwnerName), normalizedSearchFullName) > 85 ||
                            (int)o.OwnerType == (int)Dtos.Settings.OwnerType.Company &&
                            GetSimilarityScore(NormalizeName(o.OrganizationName), normalizedSearchFullName) > 85 ||
                            (int)o.OwnerType == (int)Dtos.Settings.OwnerType.Group &&
                            GetSimilarityScore(NormalizeName(o.GroupName), normalizedSearchFullName) > 85
                        ).ToList();
                }
                else
                {
                    matchingOwners = exactMatches;
                }

                // If still no match, return an error
                if (!matchingOwners.Any())
                {
                    throw new Exception($"No record found for the name: {searchingDto.FullName}");
                }
            }

            if (!string.IsNullOrEmpty(searchingDto.PhoneNumber))
            {
                // Extract the last 9 digits from the input phone number
                var lastNineDigits = searchingDto.PhoneNumber.Length > 9
                    ? searchingDto.PhoneNumber.Substring(searchingDto.PhoneNumber.Length - 9)
                    : searchingDto.PhoneNumber;

                // Fetch owners matching the phone number
                var matchingByPhone = (await _unitOfWork.OwnerRepository.ListAsync(
                    new BaseSpecification<Owner>(o => o.PhoneNumber != null &&
                                                      o.PhoneNumber.Length >= 9 &&
                                                      o.PhoneNumber.Substring(o.PhoneNumber.Length - 9) == lastNineDigits)))
                    .ToList();

                // Combine results if searching by both name and phone
                if (matchingOwners.Any())
                {
                    matchingOwners = matchingOwners.Where(o => matchingByPhone.Any(p => p.OwnerId == o.OwnerId)).ToList();
                }
                else
                {
                    matchingOwners = matchingByPhone;
                }

                // Check if no matching owners were found
                if (!matchingOwners.Any())
                {
                    throw new Exception($"No record found for the phone number: {searchingDto.PhoneNumber}");
                }
            }

            var vehicleRegistrationIds = matchingOwners
                .Select(o => o.VehicleRegistrationId)
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            Console.WriteLine($"Filtered VehicleRegistrationIds: {string.Join(", ", vehicleRegistrationIds)}");

            // ... Existing code above unchanged ...

            if (vehicleRegistrationIds.Any())
            {
                item = await _unitOfWork.VehicleRegistrationRepository.GetByVehicleRegistrationIdsAsync(vehicleRegistrationIds);
                owners = await _unitOfWork.OwnerRepository.GetByVehicleRegistrationIdsAsync(vehicleRegistrationIds);
                plates = await _unitOfWork.PlateNumberIssuanceRepository.GetByVehicleRegistrationIdsAsync(vehicleRegistrationIds);
                inspection = await _unitOfWork.VehicleInspectionRepository.GetByVehicleRegistrationIdsAsync(vehicleRegistrationIds);
               Annualinspection = await _unitOfWork.AnnualInspectionRepository.GetByVehicleRegistrationIdsAsync(vehicleRegistrationIds);
                //injunction = await _unitOfWork.VehicleInjunctionRepository.GetByVehicleRegistrationIdsAsync(vehicleRegistrationIds);
            }

            // Extract current plate per vehicle
            var currentPlates = plates
                .GroupBy(p => p.VehicleRegistrationId)
                .Select(g => g.OrderByDescending(p => p.PlateNumberIssuanceId).FirstOrDefault()) // latest per vehicle
                .Where(p => p != null)
                .ToList(); 
            
          

            // Extract previous plates for each vehicle
            var currentPlateIds = currentPlates.Select(p => p.PlateNumberIssuanceId).ToHashSet();

            var previousPlates = plates
                .Where(p => !currentPlateIds.Contains(p.PlateNumberIssuanceId))
                .ToList();

            var CurrentInspections = inspection
              .GroupBy(p => p.VehicleRegistrationId)
              .Select(g => g.OrderByDescending(p => p.VehicleInspectionId).FirstOrDefault()) // latest per vehicle
              .Where(p => p != null)
              .ToList();
            var currentInspectionIds = CurrentInspections.Select(p => p.VehicleInspectionId).ToHashSet();

            var previousInspections = inspection
                .Where(p => !currentInspectionIds.Contains(p.VehicleInspectionId))
                .ToList();
            var CurrentAnnualInspections = Annualinspection
           .GroupBy(p => p.VehicleRegistrationId)
           .Select(g => g.OrderByDescending(p => p.AnnualInspectionId).FirstOrDefault()) // latest per vehicle
           .Where(p => p != null)
           .ToList();

            // Get active and previous owners
            var activeOwnerWithMaxId = owners.Where(o => o.IsActive).MaxBy(o => o.OwnerId);
            var previousOwners = owners.Where(o => !o.IsActive).ToList();

            return new VehicleInformationDto
            {
                VehicleRegistration = item?.FirstOrDefault() != null
                    ? _mapper.Map<VehicleRegistrationDto>(item.First())
                    : new VehicleRegistrationDto { ChassisNumber = "", EngineNumber = "", ServiceNumber = "" },

                Vehicles = item != null
                    ? _mapper.Map<List<VehicleRegistrationDto>>(item)
                    : new List<VehicleRegistrationDto>(),

                CurrentOwner = activeOwnerWithMaxId != null
                    ? _mapper.Map<OwnerDto>(activeOwnerWithMaxId)
                    : new OwnerDto { EmailAddress = "", PhoneNumber = "" },

                PreviousOwners = previousOwners.Any()
                    ? _mapper.Map<List<OwnerDto>>(previousOwners)
                    : new List<OwnerDto>(),

                // Only if you want one (e.g., first vehicle's current plate)
                CurrentPlate = currentPlates.FirstOrDefault() != null
                    ? _mapper.Map<PlateNumberIssuanceDto>(currentPlates.First())
                    : new PlateNumberIssuanceDto { PlateNumber = "" },

                PreviousPlates = previousPlates.Any()
                    ? _mapper.Map<List<PlateNumberIssuanceDto>>(previousPlates)
                    : new List<PlateNumberIssuanceDto>(),

                PreviousInspections = previousInspections.Any()
                    ? _mapper.Map<List<VehicleInspectionDto>>(previousInspections)
                    : new List<VehicleInspectionDto>(),
                CurrentInspections = _mapper.Map<List<VehicleInspectionDto>>(CurrentInspections), // You need to add this to your DTO

                // Optional: if you want to return all current plates for all vehicles
                CurrentPlates = _mapper.Map<List<PlateNumberIssuanceDto>>(currentPlates),
               PreviousAnnualInspections = _mapper.Map<List<AnnualInspectionDto>>(CurrentAnnualInspections), // You need to add this to your DTO

                // You need to add this to your DTO
            };
        }

        // Helper function for fuzzy matching
        private int GetSimilarityScore(string source, string target)
        {
            return FuzzySharp.Fuzz.PartialRatio(source, target);
        }

        // Helper function to normalize names
       


        public async Task<List<VehicleRegistrationDto>> GetFiltered(VehicleRegistrationSearchDto searchDto)
        {
            var entities = await _vehicleRegistrationRepository.GetFilteredAsync(searchDto);

            return _mapper.Map<List<VehicleRegistrationDto>>(entities);
        }


        
    }
}
