//using AutoMapper;
//using DAV.Application.Common;
//using DAV.Application.Common.ApiResponse;
//using DAV.Application.Dtos.Settings;
//using DAV.Application.Dtos.VMS;
//using DAV.Domain.Common;
//using DAV.Domain.Common.Pagination;
//using DAV.Domain.Common.UnitOfWork;
//using DAV.Domain.Models.Settings;
//using DAV.Domain.Repositories;
//using DAV.Domain.Repositories.VMS;
//using DAV.Infrastructure.Persistence.Repositories.VMS;
//using DAV.Domain.Repositories.Settings;
//using DAV.Domain.Specifications;
//using DAV.Domain.Models.VMS;
//using Microsoft.EntityFrameworkCore;

//namespace DAV.Application.Services.Settings
//{
//    public class OwnerService : IOwnerService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;
//        private readonly IOwnerRepository _OwnerRepository;


//        public OwnerService(IUnitOfWork unitOfWork, IMapper mapper, IOwnerRepository OwnerRepository)
//        {
//            _unitOfWork = unitOfWork;
//            _mapper = mapper;
//            _OwnerRepository = OwnerRepository;
//            _vehicleInjunctionService = vehicleInjunctionService;
//            _VehiclePriceEstimationService = vehiclePriceEstimationService;


//        }


//        public async Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId)
//        {
//            try
//            {
//                return !await _unitOfWork.OwnerRepository
//                    .AnyAsync(v =>  v.VehicleRegistrationId == vehicleRegistrationId);
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error checking service number uniqueness: {ex.Message}");
//                throw; // Rethrow the exception to handle it higher up in the call stack
//            }
//        }

//        public async Task<ResultMessageDto> Create(OwnerDto dto)
//        {
//            var owner = _mapper.Map<Owner>(dto);

//            try
//            {
//                // Check for Service Number uniqueness if owner is not changing
//                if (!owner.IsOwnerChangining)
//                {
//                    if (!await IsServiceNumberUniqueAsync(dto.VehicleRegistrationId))
//                    {
//                        return new ResultMessageDto { Message = "Service Number already exists for this Vehicle Registration. Please choose a different one." };
//                    }
//                }

//                // Check if any estimation has IsResultIGiven as true
//                var estimationList = await _VehiclePriceEstimationService.GetListByVehicleId(dto.VehicleRegistrationId);
//                bool isEstimationConditionMet = estimationList != null && estimationList.Any(e => e.IsResultIGiven);

//                if (isEstimationConditionMet && dto.IsOwnerTransfer)
//                {
//                }
//                else if (owner.IsOwnerChangining)
//                {
//                    var vehicleRegistrations = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(owner.VehicleRegistrationId);
//                    if (vehicleRegistrations != null &&
//                        (vehicleRegistrations.IsTransfered == true ||
//                         vehicleRegistrations.IsInjucted == true 
//                        // ||
//                        //vehicleRegistrations.VehicleSourceType != (DAV.Domain.Models.VMS.VehicleSourceType)(DtoVehicleSourceType.Transfer)
//                        ))
//                    {
//                        return new ResultMessageDto
//                        {
//                            Message = "Cannot update owner.",
//                            IsSuccess = false
//                        };
//                    }
//                }

//                var previousOwners = await _unitOfWork.OwnerRepository.GetOwnersByVehicleRegistrationIdAsync(dto.VehicleRegistrationId);
//                foreach (var prevOwner in previousOwners)
//                {
//                    if (prevOwner.IsActive)
//                    {
//                        prevOwner.IsActive = false;
//                        await _unitOfWork.OwnerRepository.UpdateAsync(prevOwner);
//                    }
//                }
            

//                owner.IsActive = true;
//                await _unitOfWork.OwnerRepository.CreateAsync(owner);
//                Console.WriteLine($"Created Owner ID: {owner.OwnerId}");

//                // Update vehicle registration with the new owner
//                var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(owner.VehicleRegistrationId);
//                if (vehicleRegistration != null)
//                {
//                    vehicleRegistration.OwnerId = owner.OwnerId;
//                    Console.WriteLine($"Updating VehicleRegistration ID: {vehicleRegistration.VehicleRegistrationId} with Owner ID: {owner.OwnerId}");
//                    await _unitOfWork.VehicleRegistrationRepository.UpdateAsync(vehicleRegistration);
//                }
//                else
//                {
//                    Console.WriteLine($"Vehicle Registration with ID: {owner.VehicleRegistrationId} not found.");
//                }

//                return new ResultMessageDto { Message = "Item is created successfully" };
//            }
//            catch (DbUpdateException dbEx)
//            {
//                Console.WriteLine($"Database Update Error: {dbEx.Message}");
//                Console.WriteLine($"Inner Exception: {dbEx.InnerException?.Message}");
//                return new ResultMessageDto { Message = "An error occurred while saving the entity changes. Please try again." };
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error creating owner: {ex.Message}");
//                return new ResultMessageDto { Message = "An unexpected error occurred. Please try again." };
//            }
//        }


//        public async Task<ResultMessageDto> Delete(int id)
//        {
//            var owner = await _unitOfWork.OwnerRepository.GetByIdAsync(id);
//            if (owner == null)
//            {
//                return new ResultMessageDto { Message = "Owner not found", Id = id, IsSuccess = false };
//            }

//            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(owner.VehicleRegistrationId);
//            var vehicleCertificate = await _unitOfWork.VehicleOwnershipCertificateRepository.GetByIdAsync(owner.VehicleRegistrationId);

//            if (vehicleRegistration?.IsTransfered == true || vehicleRegistration?.IsInjucted == true || vehicleCertificate.IsPrintApproved)
//            {
//                return new ResultMessageDto { Message = "this Vehicle is Inactive.", Id = id, IsSuccess = false };
//            }

//            await _unitOfWork.OwnerRepository.DeleteAsync(owner);
//            await _unitOfWork.CompleteAsync();

//            return new ResultMessageDto { Message = "Item is deleted successfully", Id = id, IsSuccess = true };
//        }


//        public async Task<ResultMessageDto> Edit(OwnerDto dto)
//        {
//            var owner = await _unitOfWork.OwnerRepository.GetByIdAsync(dto.OwnerId);
//            if (owner == null)
//            {
//                return new ResultMessageDto { Message = "Owner not found", Id = dto.OwnerId, IsSuccess = false };
//            }

//            if (!owner.IsActive)
//            {
//                return new ResultMessageDto { Message = "Cannot edit an inactive owner.", Id = owner.OwnerId, IsSuccess = false };
//            }

//            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(owner.VehicleRegistrationId);
//            var certificate = await _unitOfWork.VehicleOwnershipCertificateRepository.GetByVehicleRegistrationIdAsync(owner.VehicleRegistrationId);


//            Console.WriteLine($"IsTransfered: {vehicleRegistration?.IsTransfered}, IsInjucted: {vehicleRegistration?.IsInjucted}");

//            if (vehicleRegistration?.IsTransfered == true || vehicleRegistration?.IsInjucted == true)
//            {
//                return new ResultMessageDto { Message = "Cannot edit owner because the vehicle is transferred or under injunction.", Id = owner.OwnerId, IsSuccess = false };
//            }

//            _mapper.Map(dto, owner);
//            await _unitOfWork.OwnerRepository.UpdateAsync(owner);
//            await _unitOfWork.CompleteAsync();

//            return new ResultMessageDto { Message = "Item updated successfully", Id = owner.OwnerId, IsSuccess = true };
//        }


//        public async Task<ApiItemResponse<OwnerDto>> GetAll(Pageable pageable)
//        {

//            var items = await _OwnerRepository.GetPageable(pageable);

//            var apiItemResponse = new ApiItemResponse<OwnerDto>
//            {
//                Data = _mapper.Map<List<OwnerDto>>(items.Content),

//                Meta = new Meta
//                {
//                    Pagination = _mapper.Map<Pagination>(items)
//                }
//            };

//            return apiItemResponse;
//        }

       
//        public async Task<IReadOnlyList<OwnerDto>> GetListS()
//        {
//            var recentVehicleRegistrations = await _unitOfWork.OwnerRepository.GetMostRecent();

//            var list = _mapper.Map<IReadOnlyList<OwnerDto>>(recentVehicleRegistrations);

//            return list;
//        }
//        public async Task<IReadOnlyList<OwnerDto>> GetListByVehicleId(int vehicleId)
//        {
//            var spec = new BaseSpecification<Owner>(o => o.VehicleRegistrationId == vehicleId && o.IsActive);
//            var owners = await _unitOfWork.OwnerRepository.ListAsync(spec);
//            var details = _mapper.Map<List<OwnerDto>>(owners);
//            return details;
//        }
//        public async Task<IReadOnlyList<OwnerDto>> GetListByVehicleIds(int vehicleId)
//        {
//            var spec = new BaseSpecification<Owner>(o => o.VehicleRegistrationId == vehicleId );
//            var owners = await _unitOfWork.OwnerRepository.ListAsync(spec);
//            var details = _mapper.Map<List<OwnerDto>>(owners);
//            return details;
//        }
//        public async Task<OwnerDto> GetCurrentOwner(int vehicleId)
//        {
//            var spec = new BaseSpecification<Owner>(o => o.VehicleRegistrationId == vehicleId);

//            var owners = await _unitOfWork.OwnerRepository.ListAsync(spec);

//            var currentOwner = owners
//                .Where(o => o.IsActive) // Filter active owners
//                .MaxBy(o => o.OwnerId); 

          

            
//            var dto = _mapper.Map<OwnerDto>(currentOwner);
//            return dto;
            
//        }



//        public async Task<OwnerDto?> GetOwnerByEstimationId(int estimationId)
//        {
//            var estimation = await _unitOfWork.VehiclePriceEstimationRepository.GetByIdAsync(estimationId);
//            if (estimation == null) return null;  // Handle missing estimation

//            var owners = await _unitOfWork.OwnerRepository.ListAsync(
//                new BaseSpecification<Owner>(o =>
//                    o.VehicleRegistrationId == estimation.VehicleRegistrationId &&
//                    o.CreatedDate <= estimation.EstimationDate
//                )
//            );

//            // Get the latest owner using multiple criteria
//            var latestOwner = owners
//                .OrderByDescending(o => o.CreatedDate)  // Primary sort by date
//                .ThenByDescending(o => o.OwnerId)       // Secondary sort by ID
//                .FirstOrDefault();

//            return latestOwner != null
//                ? _mapper.Map<OwnerDto>(latestOwner)
//                : null;
//        }


//        //public async Task<OwnerDto> GetPreviousRecentOwner(int vehicleId)
//        //{
//        //    var spec = new BaseSpecification<Owner>(o => o.VehicleRegistrationId == vehicleId && !o.IsActive);

//        //    var owners = await _unitOfWork.OwnerRepository.ListAsync(spec);

//        //    // Order by OwnerId descending and take the second most recent (i.e., max - 1)
//        //    var previousOwner = owners
//        //        .OrderByDescending(o => o.OwnerId)
//        //        .Skip(1) // Skip the most recent (if any)
//        //        .FirstOrDefault();

//        //    if (previousOwner == null)
//        //        return null;

//        //    return _mapper.Map<OwnerDto>(previousOwner);
//        //}




//        public async Task<ApiDetailResponse<OwnerDto>> GetById(int id)
//        {
//            var item = await _unitOfWork.OwnerRepository.GetByIdAsync(id);

//            var apiItemResponse = new ApiDetailResponse<OwnerDto>
//            {
//                Data = _mapper.Map<OwnerDto>(item)
//            };

//            return apiItemResponse;
//        }
//        public async Task<List<OwnerDto>> GetFiltered(VehicleRegistrationSearchDto searchDto)
//        {
//            var entities = await _OwnerRepository.GetFilteredAsync(searchDto);

//            if (entities == null || !entities.Any())
//            {
//                throw new Exception("No record found.");
//            }

//            // Map the entities to DTOs
//            return _mapper.Map<List<OwnerDto>>(entities);
//        }

//        public async Task<IReadOnlyList<OwnerDto>> GetList()
//        {
//            var list = _mapper.Map<List<OwnerDto>>(await _unitOfWork.OwnerRepository.GetAsync());
//            return list;
//        }
//        public async Task<OwnerDto?> GetMaxInjectedOwner(int vehicleInjunctionId)
//        {
//            var owners = await _unitOfWork.OwnerRepository.GetAsync();
//            var ownerDtos = _mapper.Map<List<OwnerDto>>(owners);

//            var vehicleInjunctionResponse = await _vehicleInjunctionService.GetById(vehicleInjunctionId);

//            if (vehicleInjunctionResponse == null || vehicleInjunctionResponse.Data == null)
//                return null;

//            var vehicleInjunction = vehicleInjunctionResponse.Data;

//            var ownerDto = ownerDtos.FirstOrDefault(owner => owner.OwnerId == vehicleInjunction.OwnerId);

//            return ownerDto;
//        }



       



//    }
//}
