using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.VMS;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Specifications;
using DAV.Infrastructure.Persistence.Repositories.VMS;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.VMSServices
{
    public class AnnualInspectionService : IAnnualInspectionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAnnualInspectionRepository _AnnualInspectionRepository;
        private readonly ILogger<AnnualInspectionService> _logger;
        public AnnualInspectionService(IUnitOfWork unitOfWork, IMapper mapper, IAnnualInspectionRepository AnnualInspectionRepository, ILogger<AnnualInspectionService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _AnnualInspectionRepository = AnnualInspectionRepository;
            _logger = logger;
        }


        public async Task<ResultMessageDto> Create(AnnualInspectionDto dto)
        {
            var f = _mapper.Map<AnnualInspection>(dto);
            await _unitOfWork.AnnualInspectionRepository.CreateAsync(f);

            return new ResultMessageDto
            {
                Message = "Item is created successfully",
                Id = f!.AnnualInspectionId // Use the correct property for the ID
            };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            // Retrieve the AnnualInspection by ID
            var vi = await _unitOfWork.AnnualInspectionRepository.GetByIdAsync(id);
            if (vi == null)
            {
                return new ResultMessageDto
                {
                    Message = GetLocalizedMessage("ItemNotFound"),
                    Id = id,
                    IsSuccess = false
                };
            }

            // Check if the associated VehicleRegistration is transferred
            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(vi.VehicleRegistrationId);
            if (vehicleRegistration != null && vehicleRegistration.IsTransfered == true)
            {
                return new ResultMessageDto
                {
                    Message = GetLocalizedMessage("VehicleTransferred"),
                    Id = id,
                    IsSuccess = false
                };
            }

            // Proceed with deletion if not transferred
            await _unitOfWork.AnnualInspectionRepository.DeleteAsync(vi);
            await _unitOfWork.CompleteAsync();

            return new ResultMessageDto
            {
                Message = GetLocalizedMessage("DeleteSuccess"),
                Id = id,
                IsSuccess = true
            };
        }

        public async Task<ResultMessageDto> Edit(AnnualInspectionDto dto)
        {
            // Retrieve the AnnualInspection by ID
            var vi = await _unitOfWork.AnnualInspectionRepository.GetByIdAsync(dto.AnnualInspectionId);
            if (vi == null)
            {
                return new ResultMessageDto
                {
                    Message = GetLocalizedMessage("ItemNotFound"),
                    Id = dto.AnnualInspectionId,
                    IsSuccess = false
                };
            }

            // Check if the associated VehicleRegistration is transferred
            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(vi.VehicleRegistrationId);
            if (vehicleRegistration != null && vehicleRegistration.IsInjucted ==true)
            {
                return new ResultMessageDto
                {
                    Message = GetLocalizedMessage("VehicleTransferred"),
                    Id = dto.AnnualInspectionId,
                    IsSuccess = false
                };
            }

            // Map updated values from DTO to the existing entity
            _mapper.Map(dto, vi);

            // Update the AnnualInspection in the repository
            await _unitOfWork.AnnualInspectionRepository.UpdateAsync(vi);
            await _unitOfWork.CompleteAsync();

            return new ResultMessageDto
            {
                Message = GetLocalizedMessage("UpdateSuccess"),
                Id = vi.AnnualInspectionId,
                IsSuccess = true
            };
        }
        private string GetLocalizedMessage(string key)
        {
            var messages = new Dictionary<string, string>
    {
        { "ItemNotFound", " የላን | Item not found" },
        { "VehicleTransferred", "ተዘዋዊራ እያ | This vehicle has already been transferred to another place" },
        { "UpdateSuccess", " ተሳኺዑ | Item is updated successfully" },
        { "DeleteSuccess", " በተሳካ ሁኔታ ተሰርዟል | Item is deleted successfully" }

    };

            return messages.ContainsKey(key) ? messages[key] : "Unknown message";
        }

        public async Task<ApiItemResponse<AnnualInspectionDto>> GetAll(Pageable pageable)
        {

            var items = await _AnnualInspectionRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<AnnualInspectionDto>
            {
                Data = _mapper.Map<List<AnnualInspectionDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }
        
        public async Task<IReadOnlyList<AnnualInspectionDto>> GetList()
        {
            var list = _mapper.Map<List<AnnualInspectionDto>>(await _unitOfWork.AnnualInspectionRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<AnnualInspectionDto>> GetById(int id)
        {
            var item = await _unitOfWork.AnnualInspectionRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<AnnualInspectionDto>
            {
                Data = _mapper.Map<AnnualInspectionDto>(item)
            };

            return apiItemResponse;
        }


        public async Task<List<AnnualInspectionDto>> GetFiltered(VehicleRegistrationSearchDto searchDto)
        {
            var entities = await _unitOfWork.AnnualInspectionRepository.GetFilteredAsync(searchDto);

            if (entities == null || !entities.Any())
            {
                // Option 1: Log a message
                _logger.LogInformation("No record found for this vehicle");

               

                return new List<AnnualInspectionDto>(); 
            }

            return _mapper.Map<List<AnnualInspectionDto>>(entities);
        }

        public async Task<IReadOnlyList<AnnualInspectionDto>> GetDefualList()
        {
            var recentAnnualRegistrations = await _unitOfWork.AnnualInspectionRepository.GetMostRecent();

            var list = _mapper.Map<IReadOnlyList<AnnualInspectionDto>>(recentAnnualRegistrations);

            return list;
        }
        public async Task<AnnualInspectionDto> GetCurrentInspection(int vehicleId)
        {
            var spec = new BaseSpecification<AnnualInspection>(o => o.VehicleRegistrationId == vehicleId );

            var annualinspections = await _unitOfWork.AnnualInspectionRepository.ListAsync(spec);

            if (!annualinspections.Any())
            {
                return new AnnualInspectionDto(); // Return an empty object instead of null
            }

            var latestAnnualInspection = annualinspections.MaxBy(o => o.AnnualInspectionId);

            var dto = _mapper.Map<AnnualInspectionDto>(latestAnnualInspection);

            return dto;
        }


        //public ApiDetailResponse<List<LookUpReadModel>> GetVehicleInspections(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetVehicleInspections(language);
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
