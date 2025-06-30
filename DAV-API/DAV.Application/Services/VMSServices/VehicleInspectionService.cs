using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.VMS;
using DAV.Domain.Repositories.VMS;
using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using DAV.Application.Services.AuthServices;
using Azure;
using DAV.Application.Dtos.Settings;
using DAV.Domain.Models.Settings;
using DAV.Domain.Specifications;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Infrastructure.Persistence.Repositories.VMS;

namespace DAV.Application.Services.VMSServices
{
    public class VehicleInspectionService : IVehicleInspectionService
    {
        private readonly ILogger<VehicleInspectionService> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
		private readonly IUserService _userService;


		public VehicleInspectionService(ILogger<VehicleInspectionService> logger, IUnitOfWork unitOfWork, IMapper mapper, IUserService userService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userService = userService;
        }

        public async Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId)
        {
            try
            {
                return !await _unitOfWork.VehicleInspectionRepository
                    .AnyAsync(v => v.VehicleRegistrationId == vehicleRegistrationId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking service number uniqueness for Number: {vehicleRegistrationId}, VehicleRegistrationId: {vehicleRegistrationId}");
                throw; // Rethrow the exception to handle it higher up in the call stack
            }
        }

		public async Task<ResultMessageDto> Create(VehicleInspectionDto dto)
		{
			try
			{
				if (!dto.IsChangeInspection && !await IsServiceNumberUniqueAsync( dto.VehicleRegistrationId))
				{
					return new ResultMessageDto { Message = "Service Number already exists for this Vehicle Registration. Please choose a different one." };
				}

				var vehicleInspection = _mapper.Map<VehicleInspection>(dto);

				if (dto.IsChangeInspection)
                {
                    var vehicleRegistrations = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(dto.VehicleRegistrationId);
                    if (vehicleRegistrations?.IsTransfered == true || vehicleRegistrations?.IsInjucted == true)
                    {
                        return new ResultMessageDto { Message = "መኪናው ኣክቲቭ ኣይደለም", Id = dto.VehicleInspectionId };
                    }
                    vehicleInspection.IsActive = true;

					var spec = new BaseSpecification<VehicleInspection>(o => o.VehicleRegistrationId == dto.VehicleRegistrationId && o.IsActive == true);
					var previousInspections = await _unitOfWork.VehicleInspectionRepository.ListAsync(spec);

					foreach (var inspection in previousInspections)
					{
						inspection.IsActive = false;

						await _unitOfWork.VehicleInspectionRepository.UpdateAsync(inspection);
					}
				}

				var entity = await _unitOfWork.VehicleInspectionRepository.CreateAndGetAsync(vehicleInspection);

				var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(vehicleInspection.VehicleRegistrationId);
				if (vehicleRegistration != null)
				{
					vehicleRegistration.ChassisNumber = dto.ChassisNumber;
					vehicleRegistration.EngineNumber = dto.EngineNumber;
					await _unitOfWork.VehicleRegistrationRepository.UpdateAsync(vehicleRegistration);
				}

				

				return new ResultMessageDto { Message = "Item is created successfully", Id = entity!.VehicleInspectionId };
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Error creating vehicle inspection for DTO: {dto}");

				return new ResultMessageDto { Message = $"An error occurred while creating the vehicle inspection: {ex.Message}" };
			}
		}
        public async Task<IReadOnlyList<VehicleInspectionDto>> GetDefualList()
        {
            var recentVehicleRegistrations = await _unitOfWork.VehicleInspectionRepository.GetMostRecent();

            var list = _mapper.Map<IReadOnlyList<VehicleInspectionDto>>(recentVehicleRegistrations);

            return list;
        }

        public async Task<VehicleInspectionDto> GetCurrentvehicle(int vehicleId)
        {
            var spec = new BaseSpecification<VehicleInspection>(o => o.VehicleRegistrationId == vehicleId && o.IsActive == true);

            var inspections = await _unitOfWork.VehicleInspectionRepository.ListAsync(spec);

            if (!inspections.Any())
            {
                return new VehicleInspectionDto(); // Return an empty object instead of null
            }

            var latestInspection = inspections.MaxBy(o => o.VehicleInspectionId);

            var dto = _mapper.Map<VehicleInspectionDto>(latestInspection);

            return dto;
        }


        public async Task<ResultMessageDto> Delete(int id)
        {
            var pnr = await _unitOfWork.VehicleInspectionRepository.GetByIdAsync(id);
            if (pnr == null)
            {
                return new ResultMessageDto { Message = "Vehicle inspection not found", Id = id };
            }

            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(pnr.VehicleRegistrationId);
            if (vehicleRegistration?.IsTransfered == true)
            {
                return new ResultMessageDto { Message = "መኪናው ወደ ሌላ ቦታ ስለተዘዋወረ ማጥፋት ኣይቻልም", Id = id };
            }

            await _unitOfWork.VehicleInspectionRepository.DeleteAsync(pnr);
            return new ResultMessageDto { Message = "Item is deleted successfully", Id = id };
        }

        public async Task<ResultMessageDto> Edit(VehicleInspectionDto dto)
        {
            try
            {
                var existingVehicleInspection = await _unitOfWork.VehicleInspectionRepository.GetByIdAsync(dto.VehicleInspectionId);
                if (existingVehicleInspection == null)
                {
                    return new ResultMessageDto { Message = "Vehicle inspection not found", Id = dto.VehicleInspectionId };
                }

                if (existingVehicleInspection.IsActive == false || existingVehicleInspection.IsActive == null)
                {
                    return new ResultMessageDto { Message = "Cannot update as the item is not active", Id = dto.VehicleInspectionId };
                }

                var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(existingVehicleInspection.VehicleRegistrationId);
                if (vehicleRegistration?.IsTransfered == true || vehicleRegistration?.IsInjucted == true)
                {
                    return new ResultMessageDto { Message = "መኪናው ኣክቲቭ ኣይደለም", Id = dto.VehicleInspectionId };
                }

                Console.WriteLine($"Before mapping: {JsonConvert.SerializeObject(existingVehicleInspection)}");

                _mapper.Map(dto, existingVehicleInspection);

                Console.WriteLine($"After mapping: {JsonConvert.SerializeObject(existingVehicleInspection)}");

                if (vehicleRegistration != null)
                {
                    vehicleRegistration.ChassisNumber = dto.ChassisNumber;
                    vehicleRegistration.EngineNumber = dto.EngineNumber;
                    vehicleRegistration.VehicleModelId = dto.VehicleModelId;
                    await _unitOfWork.VehicleRegistrationRepository.UpdateAsync(vehicleRegistration);
                }

                await _unitOfWork.VehicleInspectionRepository.UpdateAsync(existingVehicleInspection);

                return new ResultMessageDto { Message = "Item is updated successfully", Id = dto.VehicleInspectionId };
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"Database update error: {dbEx.Message}");
                return new ResultMessageDto { Message = "An error occurred while updating the vehicle inspection in the database." };
            }
            catch (AutoMapperMappingException mapEx)
            {
                Console.WriteLine($"AutoMapper error: {mapEx.Message}");
                return new ResultMessageDto { Message = "An error occurred while mapping the vehicle inspection data." };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General error: {ex.Message}");
                return new ResultMessageDto { Message = "An unexpected error occurred while updating the vehicle inspection." };
            }
        }


        public async Task<ApiItemResponse<VehicleInspectionDto>> GetAll(Pageable pageable)
        {
            var items = await _unitOfWork.VehicleInspectionRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<VehicleInspectionDto>
            {
                Data = _mapper.Map<List<VehicleInspectionDto>>(items.Content),
                Meta = new Meta { Pagination = _mapper.Map<Pagination>(items) }
            };

            return apiItemResponse;
        }
        public async Task<List<VehicleInspectionDto>> GetFiltered(VehicleRegistrationSearchDto searchDto)
        {
            var entities = await _unitOfWork.VehicleInspectionRepository.GetFilteredAsync(searchDto);

            return _mapper.Map<List<VehicleInspectionDto>>(entities);
        }
        public async Task<IReadOnlyList<VehicleInspectionDto>> GetList()
        {
            var items = (await _unitOfWork.VehicleInspectionRepository
                .GetAsync()
                ).OrderByDescending(v => v.VehicleInspectionId);
            return _mapper.Map<List<VehicleInspectionDto>>(items);
        }

        public async Task<ApiDetailResponse<VehicleInspectionDto>> GetById(int id)
        {
            var vehicleInspection = await _unitOfWork.VehicleInspectionRepository.GetByIdAsync(id);
            if (vehicleInspection == null)
            {
                return new ApiDetailResponse<VehicleInspectionDto> { Message = "Item not found" };
            }
            var data = _mapper.Map<VehicleInspectionDto>(vehicleInspection);
			var createdBy = await _userService.GetByUserName(vehicleInspection.CreatedBy ?? string.Empty);
            data.CreatedByFullName = $"{createdBy?.FirstName} {createdBy?.MiddleName} {createdBy?.LastName}";

            var checkedBy = await _userService.GetByUserName(vehicleInspection.CheckedBy ?? string.Empty);
            data.CheckedByFullName = $"{checkedBy?.FirstName} {checkedBy?.MiddleName} {checkedBy?.LastName}";
            var approvedBy = await _userService.GetByUserName(vehicleInspection.ApprovedBy ?? string.Empty);
            data.ApprovedFullName = $"{approvedBy?.FirstName} {approvedBy?.MiddleName} {approvedBy?.LastName}";
            var apiDetailResponse = new ApiDetailResponse<VehicleInspectionDto>
            {
             Data = data   
            };

            return apiDetailResponse;
        }
    }
}

