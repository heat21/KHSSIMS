using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Application.Services.Settings;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.VMSServices
{
    public class VehicleOwnershipTransferService : IVehicleOwnershipTransferService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IVehicleOwnershipTransferRepository _VehicleOwnershipTransferRepository;
        private readonly IOwnerService _ownerService;
        private readonly IVehiclePriceEstimationService _VehiclePriceEstimationService;

        public VehicleOwnershipTransferService(IUnitOfWork unitOfWork, IMapper mapper, IVehicleOwnershipTransferRepository VehicleOwnershipTransferRepository, IOwnerService ownerService, IVehiclePriceEstimationService vehiclePriceEstimationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _VehicleOwnershipTransferRepository = VehicleOwnershipTransferRepository;
            _ownerService = ownerService;
            _VehiclePriceEstimationService = vehiclePriceEstimationService;
        }


        public async Task<ResultMessageDto> Create(VehicleOwnershipTransferDto dto)
        {
            // Check if the vehicle has been estimated (IsResultGiven == true)
            var estimationList = await _VehiclePriceEstimationService.GetListByVehicleId(dto.VehicleRegistrationId);

            // Ensure at least one estimation exists and IsResultGiven is true
            if (estimationList == null || !estimationList.Any(e => e.IsResultIGiven))
            {
                return new ResultMessageDto { Message = "This vehicle has not been estimated. Ownership transfer cannot proceed." };
            }
            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(dto.VehicleRegistrationId);
            if (vehicleRegistration?.IsDeactivated == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently deactivated , so Owner Transfer is not allowed.", IsSuccess = false };

            }
            if (vehicleRegistration?.IsTransfered == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently Transfered to other place  , so Owner Transfer is not allowed.", IsSuccess = false };

            }
            if (vehicleRegistration?.IsInjucted == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently under Injunction to other place  , so Owner Transfer is not allowed.", IsSuccess = false };

            }
            // Check uniqueness of service number for the given VehicleRegistrationId
            // Check uniqueness of service number for the given VehicleRegistrationId
          
            var existingEntity = await _unitOfWork.VehicleOwnershipTransferRepository
  .CheckUniqness(dto.VehicleRegistrationId, dto.VehiclePriceEstimationId);
            if (existingEntity !=null)
            {
                return new ResultMessageDto { Message = "No Allowerd for one estimation additional transfer owner.", IsSuccess = false };

            }

            var transfer = _mapper.Map<VehicleOwnershipTransfer>(dto);
            await _unitOfWork.VehicleOwnershipTransferRepository.CreateAsync(transfer);

            var ownerDto = new OwnerDto            {
                FristName = dto.FristName,
                MiddleName = dto.MiddleName,
                LastName = dto.LastName,
                LocalLanguageFristName = dto.LocalLanguageFristName,
                LocalLanguageMiddleName = dto.LocalLanguageMiddleName,
                LocalLanguageLastName = dto.LocalLanguageLastName,
                Profession = dto.Profession,
                Gender = dto.Gender,
                HouseNumber = dto.HouseNumber,
                PhoneNumber = dto.PhoneNumber,
                SecondaryPhoneNumber = dto.SecondaryPhoneNumber,
                EmailAddress = dto.EmailAddress,
                IsActive = true, // Ensure the new owner is active
                IsVerified = dto.IsVerified,
                OwnerType = (Dtos.Settings.OwnerType)dto.OwnerTypes,
                GroupName = dto.GroupName,
                GroupLocalName = dto.GroupLocalName,
                OrganizationName = dto.OrganizationName,
                OrganizationLocalName = dto.OrganizationLocalName,
                POBox = dto.POBox,
                Website = dto.Website,
                Fax = dto.Fax,
                BrandName = dto.BrandName,
                TinNo = dto.TinNo,
                Remark = dto.Remark,
                KebeleName = dto.KebeleName,
                GovernmentBodyOwnerName = dto.GovernmentBodyOwnerName,
                GovernmentBodyOwnerLocalName = dto.GovernmentBodyOwnerLocalName,
                ServiceNumber = dto.ServiceNumber,
                CountryId = dto.CountryId,
                RegionId = dto.RegionId,
                ZoneId = dto.ZoneId,
                CreatedBy =dto.CreatedBy,
                CreatedDate =DateTime.Now,
                WeredaId = dto.WeredaId,
                KebeleId = dto.KebeleId,
                VehicleRegistrationId = dto.VehicleRegistrationId,
                IsOwnerChangining = true,
                IsOwnerTransfer =true// Set this based on your logic
            };

            // If IsOwnerChanging is true, deactivate previous owners for the same VehicleRegistrationId
            if (ownerDto.IsOwnerChangining)
            {
                var previousOwners = await _unitOfWork.OwnerRepository.GetOwnersByVehicleRegistrationIdAsync(dto.VehicleRegistrationId);
                foreach (var prevOwner in previousOwners)
                {
                    if (prevOwner.IsActive)
                    {
                        prevOwner.IsActive = false;
                        await _unitOfWork.OwnerRepository.UpdateAsync(prevOwner);
                    }
                }
            }

            var ownerResult = await _ownerService.Create(ownerDto);

            // Check if the owner was created successfully
            if (ownerResult.Message != "Item is created successfully")
            {
                return new ResultMessageDto { Message = "Owner could not be created: " + ownerResult.Message };
            }

            return new ResultMessageDto { Message = "Vehicle Ownership Transfer created successfully, and Owner created." };
        }

        //public async Task<bool> IsServiceNumberUniqueAsync(int vehicleRegistrationId, int estimationid)
        //{
        //    try
        //    {
        //        return !await _unitOfWork.VehicleOwnershipTransferRepository.AnyAsync(
        //            o => o.VehicleRegistrationId == vehicleRegistrationId && o.VehiclePriceEstimationId == estimationid);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error checking service number uniqueness: {ex.Message}");
        //        throw;
        //    }
        //}

        public async Task<ResultMessageDto> Delete(int id)
        {
            var vot = await _unitOfWork.VehicleOwnershipTransferRepository.GetByIdAsync(id);
            if (vot == null)
            {
                return new ResultMessageDto { Message = "Item not found", Id = id, IsSuccess = false };
            }

            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(vot.VehicleRegistrationId);
            if (vehicleRegistration?.IsTransfered == true)
            {
                return new ResultMessageDto { Message = "This vehicle has already been transferred to another place", Id = id, IsSuccess = false };
            }

            await _unitOfWork.VehicleOwnershipTransferRepository.DeleteAsync(vot);
            await _unitOfWork.CompleteAsync();

            return new ResultMessageDto { Message = "Item is deleted successfully", Id = id, IsSuccess = true };
        }

        public async Task<ResultMessageDto> Edit(VehicleOwnershipTransferDto dto)
        {
            var vot = await _unitOfWork.VehicleOwnershipTransferRepository.GetByIdAsync(dto.VehicleOwnershipTransferId);
            if (vot == null)
            {
                return new ResultMessageDto { Message = "Item not found", IsSuccess = false };
            }

            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(vot.VehicleRegistrationId);
            if (vehicleRegistration?.IsDeactivated == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently deactivated , so editing Owner Transfer is not allowed.", IsSuccess = false };

            }
            if (vehicleRegistration?.IsTransfered == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently Transfered to other place  , so editing Owner Transfer is not allowed.", IsSuccess = false };

            }
            if (vehicleRegistration?.IsInjucted == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently under Injunction to other place  , so editing Owner Transfer is not allowed.", IsSuccess = false };

            }

            _mapper.Map(dto, vot);

            await _unitOfWork.VehicleOwnershipTransferRepository.UpdateAsync(vot);
            await _unitOfWork.CompleteAsync();

            return new ResultMessageDto { Message = "Item is updated successfully", Id = vot.VehicleOwnershipTransferId, IsSuccess = true };
        }

        public async Task<List<VehicleOwnershipTransferDto>> GetFiltered(VehicleRegistrationSearchDto searchDto)
        {
            var entities = await _unitOfWork.VehicleOwnershipTransferRepository.GetFilteredAsync(searchDto);

            if (entities == null || !entities.Any())
            {
                // Option 1: Log a message



                return new List<VehicleOwnershipTransferDto>();
            }

            return _mapper.Map<List<VehicleOwnershipTransferDto>>(entities);
        }

        public async Task<IReadOnlyList<VehicleOwnershipTransferDto>> GetDefualList()
        {
            var recentAPriceEstimation = await _unitOfWork.VehicleOwnershipTransferRepository.GetMostRecent();

            var list = _mapper.Map<IReadOnlyList<VehicleOwnershipTransferDto>>(recentAPriceEstimation);

            return list;
        }


        public async Task<ApiItemResponse<VehicleOwnershipTransferDto>> GetAll(Pageable pageable)
        {

            var items = await _VehicleOwnershipTransferRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<VehicleOwnershipTransferDto>
            {
                Data = _mapper.Map<List<VehicleOwnershipTransferDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<VehicleOwnershipTransferDto>> GetList()
        {
            var list = _mapper.Map<List<VehicleOwnershipTransferDto>>(await _unitOfWork.VehicleOwnershipTransferRepository.GetAsync());
            return list;
        }


        //public async Task<VehicleOwnershipTransferDto> GetCurrentvehicle(int vehicleId)
        //{
        //    var spec = new BaseSpecification<VehicleOwnershipTransfer>(o => o.VehicleRegistrationId == vehicleId && o.IsItApproved == true);

        //    var Ownertransfer = await _unitOfWork.VehicleOwnershipTransferRepository.ListAsync(spec);

        //    if (!Ownertransfer.Any())
        //    {
        //        return null; // or handle accordingly
        //    }

        //    var latestTransfer = Ownertransfer.MaxBy(o => o.VehicleOwnershipTransferId);

        //    var dto = _mapper.Map<VehicleOwnershipTransferDto>(latestTransfer);

        //    return dto;
        //}



        public async Task<ApiDetailResponse<VehicleOwnershipTransferDto>> GetById(int id)
        {
            var item = await _unitOfWork.VehicleOwnershipTransferRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<VehicleOwnershipTransferDto>
            {
                Data = _mapper.Map<VehicleOwnershipTransferDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetVehicleOwnershipTransfers(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetVehicleOwnershipTransfers(language);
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
