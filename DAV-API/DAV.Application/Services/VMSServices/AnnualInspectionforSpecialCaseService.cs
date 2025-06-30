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
    public class AnnualInspectionforSpecialCaseService : IAnnualInspectionforSpecialCaseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAnnualInspectionRepository _AnnualInspectionRepository;
        private readonly ILogger<AnnualInspectionService> _logger;
        public AnnualInspectionforSpecialCaseService(IUnitOfWork unitOfWork, IMapper mapper, IAnnualInspectionRepository AnnualInspectionforSpecialCaseRepository, ILogger<AnnualInspectionService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _AnnualInspectionRepository = AnnualInspectionforSpecialCaseRepository;
            _logger = logger;
        }


        public async Task<ResultMessageDto> Create(AnnualInspectionforSpecialCaseDto dto)
        {
            var f = _mapper.Map<AnnualInspectionforSpecialCase>(dto);
            await _unitOfWork.AnnualInspectionforSpecialCaseRepository.CreateAsync(f);

            return new ResultMessageDto
            {
                Message = "Item is created successfully",
                Id = f!.AnnualInspectionSpecialCaseVehicleId // Use the correct property for the ID
            };
        }


        public async Task<ResultMessageDto> Delete(int id)
        {
            // Retrieve the AnnualInspectionforSpecialCase by ID
            var vi = await _unitOfWork.AnnualInspectionforSpecialCaseRepository.GetByIdAsync(id);
            if (vi == null)
            {
                return new ResultMessageDto { Message = "Item not found", Id = id, IsSuccess = false };
            }

            //// Check if the associated VehicleRegistration is transferred
            //var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(vi.VehicleRegistrationId);
            //if (vehicleRegistration?.IsTransfered == true)
            //{
            //    return new ResultMessageDto { Message = "This vehicle has already been transferred to another place", Id = id, IsSuccess = false };
            //}

            // Proceed with deletion if not transferred
            await _unitOfWork.AnnualInspectionforSpecialCaseRepository.DeleteAsync(vi);
            await _unitOfWork.CompleteAsync();

            return new ResultMessageDto { Message = "Item is deleted successfully", Id = id, IsSuccess = true };
        }

        public async Task<ResultMessageDto> Edit(AnnualInspectionforSpecialCaseDto dto)
        {
            // Retrieve the AnnualInspectionforSpecialCase by ID
            var vi = await _unitOfWork.AnnualInspectionforSpecialCaseRepository.GetByIdAsync(dto.AnnualInspectionSpecialCaseVehicleId);
            if (vi == null)
            {
                return new ResultMessageDto { Message = "Item not found", IsSuccess = false };
            }

            // Check if the associated VehicleRegistration is transferred
            //var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(vi.VehicleRegistrationId);
            //if (vehicleRegistration?.IsTransfered == true)
            //{
            //    return new ResultMessageDto { Message = "This vehicle has already been transferred to another place", Id = dto.AnnualInspectionSpecialCaseVehicleId, IsSuccess = false };
            //}

            // Map updated values from DTO to the existing entity
            _mapper.Map(dto, vi);

            // Update the AnnualInspectionforSpecialCase in the repository
            await _unitOfWork.AnnualInspectionforSpecialCaseRepository.UpdateAsync(vi);
            await _unitOfWork.CompleteAsync();

            return new ResultMessageDto { Message = "Item is updated successfully", Id = vi.AnnualInspectionSpecialCaseVehicleId, IsSuccess = true };
        }

        public async Task<ApiItemResponse<AnnualInspectionforSpecialCaseDto>> GetAll(Pageable pageable)
        {

            var items = await _AnnualInspectionRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<AnnualInspectionforSpecialCaseDto>
            {
                Data = _mapper.Map<List<AnnualInspectionforSpecialCaseDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }
        
        public async Task<IReadOnlyList<AnnualInspectionforSpecialCaseDto>> GetList()
        {
            var list = _mapper.Map<List<AnnualInspectionforSpecialCaseDto>>(await _unitOfWork.AnnualInspectionforSpecialCaseRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<AnnualInspectionforSpecialCaseDto>> GetById(int id)
        {
            var item = await _unitOfWork.AnnualInspectionforSpecialCaseRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<AnnualInspectionforSpecialCaseDto>
            {
                Data = _mapper.Map<AnnualInspectionforSpecialCaseDto>(item)
            };

            return apiItemResponse;
        }


        public async Task<List<AnnualInspectionforSpecialCaseDto>> GetFiltered(VehicleRegistrationSearchDto searchDto)
        {
            var entities = await _unitOfWork.AnnualInspectionforSpecialCaseRepository.GetFilteredAsync(searchDto);

            if (entities == null || !entities.Any())
            {
                // Option 1: Log a message
                _logger.LogInformation("No record found for this vehicle");

               

                return new List<AnnualInspectionforSpecialCaseDto>(); 
            }

            return _mapper.Map<List<AnnualInspectionforSpecialCaseDto>>(entities);
        }

        public async Task<IReadOnlyList<AnnualInspectionforSpecialCaseDto>> GetDefualList()
        {
            var recentAnnualRegistrations = await _unitOfWork.AnnualInspectionforSpecialCaseRepository.GetMostRecent();

            var list = _mapper.Map<IReadOnlyList<AnnualInspectionforSpecialCaseDto>>(recentAnnualRegistrations);

            return list;
        }
        public async Task<AnnualInspectionforSpecialCaseDto> GetCurrentInspection(int vehicleId)
        {
            var spec = new BaseSpecification<AnnualInspectionforSpecialCase>(o => o.AnnualInspectionSpecialCaseVehicleId == vehicleId );

            var annualinspections = await _unitOfWork.AnnualInspectionforSpecialCaseRepository.ListAsync(spec);

            if (!annualinspections.Any())
            {
                return new AnnualInspectionforSpecialCaseDto(); // Return an empty object instead of null
            }

            var latestAnnualInspection = annualinspections.MaxBy(o => o.AnnualInspectionSpecialCaseVehicleId);

            var dto = _mapper.Map<AnnualInspectionforSpecialCaseDto>(latestAnnualInspection);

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
