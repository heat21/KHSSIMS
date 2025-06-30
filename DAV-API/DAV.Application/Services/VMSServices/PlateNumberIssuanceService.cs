using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Repositories.VMS.VMSSetting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using DAV.Domain.Models.VMS;
using PlateState = DAV.Application.Dtos.VMS.PlateState;
using DAV.Application.Dtos.Settings;
using DAV.Domain.Models.Settings;
using DAV.Domain.Specifications;
using DAV.Infrastructure.Persistence.Repositories.VMS;

namespace DAV.Application.Services.VMSServices
{
    public class PlateNumberIssuanceService : IPlateNumberIssuanceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<PlateNumberIssuanceService> _logger;
        private readonly IPlateNumberIssuanceRepository _plateNumberIssuanceRepository;
        private readonly IMajorRepository _majorRepository;
        private readonly IVehicleOwnershipCertificateRepository _CertficateRepository;

        public PlateNumberIssuanceService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<PlateNumberIssuanceService> logger,
            IPlateNumberIssuanceRepository PlateNumberIssuanceRepository,
            IMajorRepository majorRepository,
            IVehicleOwnershipCertificateRepository certficateRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _plateNumberIssuanceRepository = PlateNumberIssuanceRepository;
            _majorRepository = majorRepository;
            _CertficateRepository = certficateRepository;
        }
        public async Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId)
        {
            try
            {
                return !await _unitOfWork.PlateNumberIssuanceRepository
                    .AnyAsync(v =>  v.VehicleRegistrationId == vehicleRegistrationId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking service number uniqueness: {ex.Message}");
                throw; // Rethrow the exception to handle it higher up in the call stack
            }
        }
		public async Task<IReadOnlyList<PlateNumberIssuanceDto>> GetListS()
		{
			var recentVehicleRegistrations = await _unitOfWork.PlateNumberIssuanceRepository.GetMostRecent();
			var list = _mapper.Map<IReadOnlyList<PlateNumberIssuanceDto>>(recentVehicleRegistrations);

			//foreach (var plate in list)
			//{
			//	var major = await _majorRepository.GetByIdAsync(plate.MajorId ?? 0);
			//	plate.FullPlateNumber = $"{major?.LocalLanguageCode}_{major?.MajorCode}_{plate.PlateNumber}";
			//}

			return list;
		}


		public async Task<ResultMessageDto> Create(PlateNumberIssuanceDto dto)
        {
            var entity = _mapper.Map<PlateNumberIssuanceDto>(dto);

            try
            {
                if (dto.VehicleRegistrationId == null)
                {
                    return new ResultMessageDto { Message = "Vehicle Registration ID is required.", IsSuccess = false };
                }

                // Check if PlateState is not 'PlateIssuance' and IsChangingPlate is false
                // If IsChangingPlate is true, skip the uniqueness check
                if (entity.PlateState == PlateState.PlateIssuance && entity.IsChanginingPlate == false)
                {
                    // Check uniqueness of service number for the given VehicleRegistrationId
                    if (!await IsServiceNumberUniqueAsync( dto.VehicleRegistrationId ?? 0))
                    {
                        return new ResultMessageDto { Message = "Service Number already exists for this Vehicle Registration. Please choose a different one.", IsSuccess = false };
                    }
                }
                var vehicleRegistrations = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(dto.VehicleRegistrationId?? 0);
                if (vehicleRegistrations?.IsTransfered == true || vehicleRegistrations?.IsInjucted == true)
                {
                    return new ResultMessageDto { Message = "Can not create or change owner because the vehicle is inactive.", IsSuccess = false };
                }
                var certificate = _mapper.Map<PlateNumberIssuance>(dto);

                // Retrieve the Major entity using MajorId
                var major = await _unitOfWork.MajorRepository.GetByIdAsync(certificate.MajorId);
                if (major == null)
                {
                    _logger.LogWarning($"MajorId {certificate.MajorId} not found.");
                    return new ResultMessageDto { Message = "Invalid MajorId", IsSuccess = false };
                }

                certificate.FullPlateNumber = $"{major.LocalLanguageCode}_{major.MajorCode}_{certificate.PlateNumber}";

                var existingPlate = await _unitOfWork.PlateNumberIssuanceRepository
                    .FindAsync(p => p.FullPlateNumber == certificate.FullPlateNumber);

                if (existingPlate != null )
                {
                    return new ResultMessageDto { Message = "FullPlateNumber already exists. Please choose a different one.", IsSuccess = false };
                }



                var entitys = await _unitOfWork.PlateNumberIssuanceRepository.CreateAsync(certificate);
                if (entity.IsChanginingPlate == true)
                {
                    var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(certificate.VehicleRegistrationId ?? 0);
                    if (vehicleRegistration != null)
                    {
                        vehicleRegistration.IsItReturnByChangePlate = false;

                        await _unitOfWork.VehicleRegistrationRepository.UpdateAsync(vehicleRegistration);
                    }
                }

                await _unitOfWork.CompleteAsync();
               

                return new ResultMessageDto { Message = "Item created successfully", IsSuccess = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating plate number issuance");
                return new ResultMessageDto { Message = "An error occurred while creating the item", IsSuccess = false };
            }
        }

		public async Task<List<PlateNumberIssuanceDto>> GetFiltered(VehicleRegistrationSearchDto searchDto)
		{
			var entities = await _unitOfWork.PlateNumberIssuanceRepository.GetFilteredAsync(searchDto);
			var dtoList = _mapper.Map<List<PlateNumberIssuanceDto>>(entities);

			//foreach (var dto in dtoList)
			//{
			//	var major = await _majorRepository.GetByIdAsync(dto.MajorId ?? 0);
			//	dto.FullPlateNumber = $"{major?.LocalLanguageCode}_{major?.MajorCode}_{dto.PlateNumber}";
			//}

			return dtoList;
		}




		public async Task<PlateNumberIssuanceDto> GetCurrentPlate(int vehicleId)
		{
			var spec = new BaseSpecification<PlateNumberIssuance>(o => o.VehicleRegistrationId == vehicleId);
			var plates = await _unitOfWork.PlateNumberIssuanceRepository.ListAsync(spec);
			var currentPlate = plates.MaxBy(o => o.PlateNumberIssuanceId);
			var dto = _mapper.Map<PlateNumberIssuanceDto>(currentPlate);

			//var major = await _majorRepository.GetByIdAsync(dto.MajorId ?? 0);
			//dto.FullPlateNumber = $"{major?.LocalLanguageCode}_{major?.MajorCode}_{dto.PlateNumber}";

			return dto;
		}

		public async Task<PlateNumberIssuanceDto> GetOldPlate(int vehicleId)
        {
            var spec = new BaseSpecification<PlateNumberIssuance>(o => o.VehicleRegistrationId == vehicleId);

            var plates = await _unitOfWork.PlateNumberIssuanceRepository.ListAsync(spec);

            if (plates.Count < 2)
            {
                return null; // Or handle it differently (e.g., throw an exception or return a default value)
            }

            var previousPlate = plates.OrderByDescending(o => o.PlateNumberIssuanceId).Skip(1).FirstOrDefault();

            var dto = _mapper.Map<PlateNumberIssuanceDto>(previousPlate);

            return dto;
        }


        public async Task<ResultMessageDto> Delete(int id)
        {
            var plateNumberIssuance = await _unitOfWork.PlateNumberIssuanceRepository.GetByIdAsync(id);
            if (plateNumberIssuance == null)
            {
                return new ResultMessageDto { Message = "Item not found", Id = id, IsSuccess = false };
            }
            // Check if the associated VehicleRegistration is transferred
            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(plateNumberIssuance.VehicleRegistrationId ?? 0);
            var certificate = await _unitOfWork.VehicleOwnershipCertificateRepository.GetByIdAsync(plateNumberIssuance.VehicleRegistrationId ?? 0);

            if (vehicleRegistration?.IsTransfered == true || vehicleRegistration?.IsInjucted == true || certificate.IsPrintApproved)
            {
                return new ResultMessageDto { Message = "This vehicle has already been transferred to another place", Id = id, IsSuccess = false };
            }


            await _unitOfWork.CompleteAsync();

            return new ResultMessageDto { Message = "Item deleted successfully", Id = id, IsSuccess = true };
        }

        public async Task<ResultMessageDto> Edit(PlateNumberIssuanceDto dto)
        {
            var plateNumberIssuance = await _unitOfWork.PlateNumberIssuanceRepository.GetByIdAsync(dto.PlateNumberIssuanceId);
            if (plateNumberIssuance == null)
            {
                return new ResultMessageDto { Message = "Item not found", IsSuccess = false };
            }

            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(plateNumberIssuance.VehicleRegistrationId ?? 0);
            var certificate = await _unitOfWork.VehicleOwnershipCertificateRepository.GetByVehicleRegistrationIdAsync(plateNumberIssuance.VehicleRegistrationId ?? 0);

            if (certificate?.IsPrintApproved ==true && dto.IsPlateLost == false )
            {
                return new ResultMessageDto { Message = "This vehicle can not edited because Libre has been already printed", Id = dto.PlateNumberIssuanceId, IsSuccess = false };
            }

            if (vehicleRegistration?.IsDeactivated == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently deactivated , so editing Plate is not allowed.", IsSuccess = false };

            }
            if (vehicleRegistration?.IsTransfered == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently Transfered to other place  , so editing Plate is not allowed.", IsSuccess = false };

            }
            if (vehicleRegistration?.IsInjucted == true && dto.IsPlateLost == false)
            {
                return new ResultMessageDto { Message = "This vehicle is currently under Injunction to other place  , so editing Plate is not allowed.", IsSuccess = false };

            }


            _mapper.Map(dto, plateNumberIssuance);

            var major = await _unitOfWork.MajorRepository.GetByIdAsync(plateNumberIssuance.MajorId);
            if (major == null)
            {
                _logger.LogWarning($"MajorId {plateNumberIssuance.MajorId} not found.");
                return new ResultMessageDto { Message = "Invalid MajorId", IsSuccess = false };
            }

            plateNumberIssuance.FullPlateNumber = $"{major.LocalLanguageCode}_{major.MajorCode}_{plateNumberIssuance.PlateNumber}";

            await _unitOfWork.PlateNumberIssuanceRepository.UpdateAsync(plateNumberIssuance);
            await _unitOfWork.CompleteAsync();

            return new ResultMessageDto
            {
                Message = "Item updated successfully",
                Id = plateNumberIssuance.PlateNumberIssuanceId,
                IsSuccess = true
            };
        }



        public async Task<ApiItemResponse<PlateNumberIssuanceDto>> GetAll(Pageable pageable)
        {
            var items = await _plateNumberIssuanceRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<PlateNumberIssuanceDto>
            {
                Data = _mapper.Map<List<PlateNumberIssuanceDto>>(items.Content),
                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }




        public async Task<IReadOnlyList<PlateNumberIssuanceDto>> GetList()
        {
            var list = _mapper.Map<List<PlateNumberIssuanceDto>>(await _unitOfWork.PlateNumberIssuanceRepository.GetAsync());
            return list;
        }

        //public async Task<IReadOnlyList<PlateNumberIssuanceDto>> GetList()
        //{
        //    var plates = await _unitOfWork.PlateNumberIssuanceRepository.GetAsync();
        //    var list = new List<PlateNumberIssuanceDto>();

           

        //    return list;
        //}
		public async Task<IReadOnlyList<PlateNumberIssuanceDto>> GetListByVehicleId(int vehicleId)
		{
			var spec = new BaseSpecification<PlateNumberIssuance>(o => o.VehicleRegistrationId == vehicleId);
			var plateList = await _unitOfWork.PlateNumberIssuanceRepository.ListAsync(spec);
			var details = _mapper.Map<List<PlateNumberIssuanceDto>>(plateList);

			//var updatedDetails = new List<PlateNumberIssuanceDto>();

			//foreach (var plate in details)
			//{
			//	var major = await _majorRepository.GetByIdAsync(plate.MajorId??0);
			//	plate.FullPlateNumber = $"{major?.LocalLanguageCode}_{major?.MajorCode}_{plate.PlateNumber}";
			//	updatedDetails.Add(plate);
			//}
			return details;
		}

		public async Task<ApiDetailResponse<PlateNumberIssuanceDto>> GetById(int id)
		{
			var item = await _unitOfWork.PlateNumberIssuanceRepository.GetByIdAsync(id);
			var dto = _mapper.Map<PlateNumberIssuanceDto>(item);

			//var major = await _majorRepository.GetByIdAsync(dto.MajorId ?? 0);
			//dto.FullPlateNumber = $"{major?.LocalLanguageCode}_{major?.MajorCode}_{dto.PlateNumber}";

			return new ApiDetailResponse<PlateNumberIssuanceDto> { Data = dto };
		}

	}
}
