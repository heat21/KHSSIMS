using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Application.Services.AuthServices;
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
using DAV.Infrastructure.Utility;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DAV.Application.Services.VMSServices
{
    public class VehicleInjunctionService : IVehicleInjunctionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IVehicleInjunctionRepository _VehicleInjunctionRepository;
        private readonly IUserService _userService;
        private readonly ILogger<VehicleInjunctionService> _logger;

        public VehicleInjunctionService(IUnitOfWork unitOfWork, IMapper mapper, IVehicleInjunctionRepository VehicleInjunctionRepository, IUserService userService, ILogger<VehicleInjunctionService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _VehicleInjunctionRepository = VehicleInjunctionRepository;
            _userService = userService;
            _logger = logger;


        }

        public async Task<ResultMessageDto> Create(VehicleInjunctionDto dto)
        {
            _logger.LogInformation("Processing injunction for VehicleRegistrationId: {VehicleRegistrationId}", dto.VehicleRegistrationId);

            var entity = _mapper.Map<VehicleInjunction>(dto);
            _logger.LogDebug("Mapped VehicleInjunction: {@Entity}", entity);

            // Retrieve the VehicleRegistration based on the VehicleRegistrationId
            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository
                .FirstOrDefaultAsync(vr => vr.VehicleRegistrationId == dto.VehicleRegistrationId);

            if (vehicleRegistration == null)
            {
                _logger.LogWarning("Vehicle registration not found for VehicleRegistrationId: {VehicleRegistrationId}", dto.VehicleRegistrationId);
                return new ResultMessageDto { Id = 0, IsSuccess = false, Message = "Vehicle registration not found." };
            }

            if (entity.InjunctionStatus == InjunctionStatus.Injunction)
            {
                // Handle new injunction
                entity.IsInjunctionApproved = true;
                _logger.LogDebug("Creating new injunction with Amount: {InjunctionAmount}", entity.InjunctionAmount);
            }
            else if (entity.InjunctionStatus == InjunctionStatus.InjunctionLifted)
            {
                // Handle lifting an injunction
                var matchingInjunction = await _unitOfWork.VehicleInjunctionRepository
                    .FindByCondition(vi => vi.VehicleRegistrationId == entity.VehicleRegistrationId &&
                                           vi.InjunctionLetterNumber == entity.InjunctionLetterNumber)
                    .OrderByDescending(vi => vi.CreatedDate)
                    .FirstOrDefaultAsync();

                if (matchingInjunction == null)
                {
                    _logger.LogWarning("No matching injunction found to lift for VehicleRegistrationId: {VehicleRegistrationId}", entity.VehicleRegistrationId);
                    return new ResultMessageDto { Id = 0, IsSuccess = false, Message = "No matching injunction found to lift." };
                }

                decimal updatedAmount = (matchingInjunction.InjunctionAmount ?? 0) - (entity.InjunctionLiftedAmount ?? 0);
                entity.IsInjunctionApproved = updatedAmount > 0;
                entity.InjunctionAmount = updatedAmount;
                //matchingInjunction.InjunctionAmount = Math.Max(updatedAmount, 0);
                //await _unitOfWork.VehicleInjunctionRepository.UpdateAsync(matchingInjunction);

                _logger.LogDebug(
                    updatedAmount > 0
                        ? "Injunction partially lifted. Updated Amount: {UpdatedAmount}"
                        : "Injunction fully lifted.",
                    updatedAmount);
            }

            entity.VehicleRegistrationId = vehicleRegistration.VehicleRegistrationId;
            _logger.LogDebug("Set VehicleRegistrationId to {VehicleRegistrationId}", vehicleRegistration.VehicleRegistrationId);

            var isSuccess = await _unitOfWork.VehicleInjunctionRepository.CreateAsync(entity);

            if (isSuccess)
            {
                var injunctions = await _unitOfWork.VehicleInjunctionRepository
                    .FindByCondition(vi => vi.VehicleRegistrationId == vehicleRegistration.VehicleRegistrationId)
                    .ToListAsync();

                // Calculate the boolean sums
                int totalApprovedCount = injunctions.Count(vi => vi.IsInjunctionApproved ==true);
                int totalLiftedApprovedCount = injunctions.Count(vi => vi.IsInjunctionLiftedApprovedBy == true);

                // Determine if the vehicle is still injunctioned based on the difference
                vehicleRegistration.IsInjucted = totalApprovedCount - totalLiftedApprovedCount != 0;

                await _unitOfWork.VehicleRegistrationRepository.UpdateAsync(vehicleRegistration);
            


            _logger.LogInformation(
                    "Updated VehicleRegistration.IsInjucted to {IsInjucted} for VehicleRegistrationId: {VehicleRegistrationId}",
                    vehicleRegistration.IsInjucted,
                    vehicleRegistration.VehicleRegistrationId);
            }


            return new ResultMessageDto
            {
                Id = entity.VehicleInjunctionId,
                IsSuccess = true,
                Message = entity.InjunctionStatus == InjunctionStatus.Injunction
                    ? "Injunction created successfully."
                    : "Injunction lifted successfully."
            };
        }



        private void NotifyInjunctionAmountSubmission(decimal amount)
        {
            // Example notification logic (replace with actual implementation)
            Console.WriteLine($"Injunction amount submitted: {amount}");

            // Replace this with your actual notification mechanism, e.g., sending an email, triggering an alert, etc.
            try
            {
                // Example email notification (you need to implement this method)
                SendEmailNotification("Injunction amount submitted", $"Amount: {amount}");
            }
            catch (Exception ex)
            {
                // Handle notification failure gracefully
                Console.WriteLine($"Failed to send notification: {ex.Message}");
                // Log the exception or handle it according to your application's error handling strategy
            }
        }

        private void SendEmailNotification(string subject, string message)
        {
            // Example email sending logic (replace with your actual implementation)
            // This is a placeholder method; implement your actual email sending code here
            // Example using SMTP or other email sending service/API
            // Ensure to handle exceptions and errors appropriately
            Console.WriteLine($"Sending email notification: Subject: {subject}, Message: {message}");
            // Implement your email sending logic here
        }

    

        public async Task<ApiItemResponse<VehicleInjunctionDto>> GetAll(Pageable pageable)
        {

            var items = await _VehicleInjunctionRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<VehicleInjunctionDto>
            {
                Data = _mapper.Map<List<VehicleInjunctionDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }


        public async Task<IReadOnlyList<VehicleInjunctionDto>> GetListS()
        {
            var recentVehicleRegistrations = await _unitOfWork.VehicleInjunctionRepository.GetMostRecent();

            var list = _mapper.Map<IReadOnlyList<VehicleInjunctionDto>>(recentVehicleRegistrations);

            return list;
        }
        public async Task<List<VehicleInjunctionDto>> GetFiltered(VehicleRegistrationSearchDto searchDto)
        {
            var entities = await _unitOfWork.VehicleInjunctionRepository.GetFilteredAsync(searchDto);

            return _mapper.Map<List<VehicleInjunctionDto>>(entities);
        }


        public async Task<IReadOnlyList<VehicleInjunctionDto>> GetAllCurrentInjucted(int vehicleId)
        {
            // Fetch injunctions based on the vehicle ID.
            var spec = new BaseSpecification<VehicleInjunction>(o => o.VehicleRegistrationId == vehicleId);
            var injunctions = await _unitOfWork.VehicleInjunctionRepository.ListAsync(spec);

            // Identify InjunctionLetterNumbers that should be excluded
            var excludedLetterNumbers = injunctions
                .Where(o => o.IsInjunctionApproved == true) // Records where injunction is approved
                .Select(o => o.InjunctionLetterNumber)
                .Distinct()
                .Where(letterNumber =>
                    injunctions.Any(o =>
                        o.InjunctionLetterNumber == letterNumber &&
                        o.IsInjunctionLiftedApprovedBy == true)) // Records with the same letter number but lifted
                .ToHashSet();

            // Filter injunctions, excluding the ones with the identified InjunctionLetterNumbers
            var filteredInjunctions = injunctions
                .Where(o => !excludedLetterNumbers.Contains(o.InjunctionLetterNumber))
                .ToList();

            // Map the filtered list to VehicleInjunctionDto
            return _mapper.Map<IReadOnlyList<VehicleInjunctionDto>>(filteredInjunctions);
        }



        public async Task<ApiDetailResponse<VehicleInjunctionDto>> GetOneCurrentInjucted(int vehicleId)
        {
            // Fetching injunctions that match the specification
            var spec = new BaseSpecification<VehicleInjunction>(o => o.VehicleRegistrationId == vehicleId);
            var injunctions = await _unitOfWork.VehicleInjunctionRepository.ListAsync(spec);

            // Filter and sort injunctions
            var currentInjunctions = injunctions.Where(o => o.IsInjunctionApproved ==true).ToList();
            var sortedInjunctions = currentInjunctions.OrderByDescending(o => o.VehicleInjunctionId).ToList();

            // Get the most recent injunction
            var maxInjunction = sortedInjunctions.FirstOrDefault();

            // Adjust the injunction amount if there is a previous injunction
            if (maxInjunction != null && sortedInjunctions.Count > 1)
            {
                var previousInjunction = sortedInjunctions.Skip(1).FirstOrDefault();
                if (previousInjunction != null)
                {
                    maxInjunction.InjunctionAmount -= previousInjunction.InjunctionAmount;
                }
            }

            // Map the result to the DTO
            var data = _mapper.Map<VehicleInjunctionDto>(maxInjunction);

            // Wrap the result in an ApiDetailResponse
            var apiDetailResponse = new ApiDetailResponse<VehicleInjunctionDto>
            {
                Data = data
            };

            return apiDetailResponse;
        }




        public async Task<IReadOnlyList<VehicleInjunctionDto>> GetList()
        {
            var list = _mapper.Map<List<VehicleInjunctionDto>>(await _unitOfWork.VehicleInjunctionRepository.GetAsync());
            return list;
        }

        
    public async Task<ApiDetailResponse<VehicleInjunctionDto>> GetById(int id)
    {
        var item = await _unitOfWork.VehicleInjunctionRepository.GetByIdAsync(id);
        if (item == null)
        {
            return new ApiDetailResponse<VehicleInjunctionDto> { Message = "Item not found" };
        }
        var data = _mapper.Map<VehicleInjunctionDto>(item);
        var createdBy = await _userService.GetByUserName(item.CreatedBy ?? string.Empty);
        data.CreatedByFullName = $"{createdBy?.FirstName} {createdBy?.MiddleName} {createdBy?.LastName}";

       
        var apiDetailResponse = new ApiDetailResponse<VehicleInjunctionDto>
        {
            Data = data
        };

        return apiDetailResponse;
    }


        public async Task<ResultMessageDto> Edit(VehicleInjunctionDto dto)
        {
            // Retrieve the vehicle injunction record
            var pnr = await _unitOfWork.VehicleInjunctionRepository.GetByIdAsync(dto.VehicleInjunctionId);
            if (pnr == null)
            {
                return new ResultMessageDto { Message = "Vehicle injunction not found", Id = dto.VehicleInjunctionId };
            }

            // Retrieve associated vehicle registration to check IsTransfered
            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(pnr.VehicleRegistrationId ?? 0);
            if (vehicleRegistration?.IsTransfered == true)
            {
                return new ResultMessageDto { Message = "This vehicle has already been transferred to another place", Id = dto.VehicleInjunctionId };
            }
            if (vehicleRegistration?.IsDeactivated == true)
            {
                return new ResultMessageDto { Message = "This vehicle  is  currently deactivated ", Id = dto.VehicleInjunctionId };
            }

            // Proceed with mapping and updating if not transferred
            _mapper.Map(dto, pnr);
            await _unitOfWork.VehicleInjunctionRepository.UpdateAsync(pnr);

            return new ResultMessageDto { Message = "Item is updated successfully", Id = pnr.VehicleInjunctionId };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            // Retrieve the vehicle injunction record
            var pnr = await _unitOfWork.VehicleInjunctionRepository.GetByIdAsync(id);
            if (pnr == null)
            {
                return new ResultMessageDto { Message = "Vehicle injunction not found", Id = id };
            }

            // Retrieve the associated vehicle registration to check IsTransfered
            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(pnr.VehicleRegistrationId ?? 0);
            if (vehicleRegistration?.IsTransfered == true)
            {
                return new ResultMessageDto { Message = "This vehicle has already been transferred to another place", Id = id };
            }

            // Proceed with deletion if not transferred
            await _unitOfWork.VehicleInjunctionRepository.DeleteAsync(pnr);

            return new ResultMessageDto { Message = "Item is deleted successfully", Id = id };
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetVehicleInjunctions(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetVehicleInjunctions(language);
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
