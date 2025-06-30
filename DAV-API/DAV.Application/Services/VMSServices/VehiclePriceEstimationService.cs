using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Specifications;
using DAV.Infrastructure.Persistence.Repositories.VMS;
using DAV.Application.Services.AuthServices;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Mvc;
using DAV.Application.Dtos.VMS.VMSSetting;

namespace DAV.Application.Services.VMSServices
{
    public class VehiclePriceEstimationService : IVehiclePriceEstimationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IVehiclePriceEstimationRepository _VehiclePriceEstimationRepository;
        private readonly IUserService _userService;
        private readonly IPlateNumberIssuanceService _plateService;

        public VehiclePriceEstimationService(IUnitOfWork unitOfWork, IMapper mapper, IVehiclePriceEstimationRepository VehiclePriceEstimationRepository, IUserService userService, IPlateNumberIssuanceService plateservice)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _VehiclePriceEstimationRepository = VehiclePriceEstimationRepository;
            _userService = userService;
            _plateService =plateservice;   

        }


        public async Task<ResultMessageDto> Create(VehiclePriceEstimationDto dto)
        {
            var plates = await _plateService.GetCurrentPlate(dto.VehicleRegistrationId??0);

            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository
                .FirstOrDefaultAsync(vr => vr.VehicleRegistrationId == dto.VehicleRegistrationId);

            if (vehicleRegistration == null)
            {
                return new ResultMessageDto { Message = "Vehicle registration not found.", IsSuccess = false };
            }
            if (vehicleRegistration.IsDeactivated == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently deactivated , so estimation is not allowed.", IsSuccess = false };

            }
            if (vehicleRegistration.IsTransfered == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently Transfered to other place  , so estimation is not allowed.", IsSuccess = false };

            }
            if (vehicleRegistration.IsInjucted == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently under Injunction to other place  , so estimation is not allowed.", IsSuccess = false };

            }

            if (plates.IsTemporary ==true)
            {
                return new ResultMessageDto { Message = "This vehicle is has temporary plate, so estimation is not allowed.", IsSuccess = false };

            }


            var vehiclePriceEstimation = _mapper.Map<VehiclePriceEstimation>(dto);
            await _unitOfWork.VehiclePriceEstimationRepository.CreateAsync(vehiclePriceEstimation);
            await _unitOfWork.CompleteAsync();

            var vehicleRegistrations = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(vehiclePriceEstimation.VehicleRegistrationId??0);
            if (vehicleRegistrations != null && vehiclePriceEstimation.IsTaxiPaid ==true)
            {
                vehicleRegistrations.DutyFree = false;
                await _unitOfWork.VehicleRegistrationRepository.UpdateAsync(vehicleRegistration);
            }
            return new ResultMessageDto { Message = "Item is created successfully", IsSuccess = true };
        }


        public async Task<ResultMessageDto> Delete(int id)
        {
            var vpe = await _unitOfWork.VehiclePriceEstimationRepository.GetByIdAsync(id);
            if (vpe == null)
            {
                return new ResultMessageDto { Message = "Vehicle price estimation not found", Id = id };
            }

            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(vpe.VehicleRegistrationId??0);
            if (vehicleRegistration?.IsTransfered == true || vehicleRegistration?.IsInjucted == true)
            {
                return new ResultMessageDto { Message = "This vehicle has already been transferred to another place", Id = id };
            }

            await _unitOfWork.VehiclePriceEstimationRepository.DeleteAsync(vpe);
            return new ResultMessageDto { Message = "Item is deleted successfully", Id = id };
        }

        public async Task<ResultMessageDto> Edit(VehiclePriceEstimationDto dto)
        {
            var vpe = await _unitOfWork.VehiclePriceEstimationRepository.GetByIdAsync(dto.VehiclePriceEstimationId);
            if (vpe == null)
            {
                return new ResultMessageDto { Message = "Vehicle price estimation not found", Id = dto.VehiclePriceEstimationId };
            }

            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(vpe.VehicleRegistrationId ?? 0);
            //if (vehicleRegistration?.IsTransfered == true || vehicleRegistration?.IsInjucted == true)
            //{
            //    return new ResultMessageDto { Message = "This vehicle has already been transferred to another place or it is under injunction", Id = dto.VehiclePriceEstimationId };
            //}
            if (vehicleRegistration?.IsDeactivated == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently deactivated , so editing estimation is not allowed.", IsSuccess = false };

            }
            if (vehicleRegistration?.IsTransfered == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently Transfered to other place  , so editing estimation is not allowed.", IsSuccess = false };

            }
            if (vehicleRegistration?.IsInjucted == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently under Injunction to other place  , so editing estimation is not allowed.", IsSuccess = false };

            }
            _mapper.Map(dto, vpe);
            await _unitOfWork.VehiclePriceEstimationRepository.UpdateAsync(vpe);

            return new ResultMessageDto { Message = "Item is updated successfully", Id = vpe.VehiclePriceEstimationId };
        }

        public async Task<ApiItemResponse<VehiclePriceEstimationDto>> GetAll(Pageable pageable)
        {

            var items = await _VehiclePriceEstimationRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<VehiclePriceEstimationDto>
            {
                Data = _mapper.Map<List<VehiclePriceEstimationDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }



        public async Task<List<VehiclePriceEstimationDto>> GetFiltered(VehicleRegistrationSearchDto searchDto)
        {
            var entities = await _VehiclePriceEstimationRepository.GetFilteredAsync(searchDto);

            if (entities == null || !entities.Any())
            {
                // Option 1: Log a message



                return new List<VehiclePriceEstimationDto>();
            }

            return _mapper.Map<List<VehiclePriceEstimationDto>>(entities);
        }

        public async Task<IReadOnlyList<VehiclePriceEstimationDto>> GetDefualList()
        {
            var recentAPriceEstimation = await _VehiclePriceEstimationRepository.GetMostRecent();

            var list = _mapper.Map<IReadOnlyList<VehiclePriceEstimationDto>>(recentAPriceEstimation);

            return list;
        }



        public async Task<IReadOnlyList<VehiclePriceEstimationDto>> GetListByVehicleId(int vehicleId)
        {
            var spec = new BaseSpecification<VehiclePriceEstimation>(o => o.VehicleRegistrationId == vehicleId);
            var owners = await _unitOfWork.VehiclePriceEstimationRepository.ListAsync(spec);

            var currentOwner = owners
                .Where(o => o.IsResultIGiven) // Filter active owners
                .MaxBy(o => o.VehiclePriceEstimationId); // Get the owner with the maximum OwnerId

            if (currentOwner == null)
            {
                return new List<VehiclePriceEstimationDto>(); // Return an empty list of the expected type
            }





            var details = new List<VehiclePriceEstimationDto> { _mapper.Map<VehiclePriceEstimationDto>(currentOwner) };
            return details;
        }
        public async Task<IReadOnlyList<VehiclePriceEstimationDto>> GetList()
        {
            var list = _mapper.Map<List<VehiclePriceEstimationDto>>(await _unitOfWork.VehiclePriceEstimationRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<VehiclePriceEstimationDto>> GetById(int id)
        {
            var item = await _unitOfWork.VehiclePriceEstimationRepository.GetByIdAsync(id);

            if (item == null)
            {
                return new ApiDetailResponse<VehiclePriceEstimationDto>
                {
                    
                    Success = false
                };
            }

          
            var data = _mapper.Map<VehiclePriceEstimationDto>(item);

            var createdBy = await _userService.GetByUserName(item.CreatedBy ?? string.Empty);

            if (createdBy != null)
            {
                data.CreatedByFullName = $"{createdBy.FirstName} {createdBy.MiddleName} {createdBy.LastName}";
            }
            else
            {
                data.CreatedByFullName = "Unknown User"; // or handle it however you see fit
            }

            var apiItemResponse = new ApiDetailResponse<VehiclePriceEstimationDto>
            {
                Data = data,
                Success = true // Assuming you want to indicate success
            };

            return apiItemResponse;
        }


        //public ApiDetailResponse<List<LookUpReadModel>> GetVehiclePriceEstimations(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetVehiclePriceEstimations(language);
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