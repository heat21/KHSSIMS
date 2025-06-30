using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.VMS;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.VMS;
using DAV.Infrastructure.Persistence.Repositories.VMS;
using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DAV.Application.Dtos.Settings;
using DAV.Domain.Models.Settings;
using DAV.Domain.Specifications;
using System.ComponentModel.DataAnnotations;
using DAV.Application.Dtos.VMS.VMSSetting;

namespace DAV.Application.Services.VMSServices
{
    public class VehicleOwnershipCertificateService : IVehicleOwnershipCertificateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IVehicleOwnershipCertificateRepository _VehicleOwnershipCertificateRepository;
        private readonly ILogger<VehicleOwnershipCertificateService> _logger;

        public VehicleOwnershipCertificateService(IUnitOfWork unitOfWork, IMapper mapper, IVehicleOwnershipCertificateRepository VehicleOwnershipCertificateRepository, ILogger<VehicleOwnershipCertificateService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _VehicleOwnershipCertificateRepository = VehicleOwnershipCertificateRepository;
            _logger = logger;
        }

       
        public async Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId)
        {
            try
            {
                return !await _unitOfWork.VehicleOwnershipCertificateRepository
                    .AnyAsync(v => v.VehicleRegistrationId == vehicleRegistrationId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking service number uniqueness: {ex.Message}");
                throw; // Rethrow the exception to handle it higher up in the call stack
            }
        }


        public async Task<ResultMessageDto> Create(VehicleOwnershipCertificateDto dto)
        {
            try
            {
                if (!await IsServiceNumberUniqueAsync( dto.VehicleRegistrationId))
                {
                    return new ResultMessageDto { Message = "Service Number already exists for this Vehicle Registration. Please choose a different one." };
                }

                _logger.LogInformation("Creating VehicleOwnershipCertificate with data: {@Dto}", dto);

                _logger.LogInformation("Service Number being checked for uniqueness: {ServiceNumber}", dto.ServiceNumber);
               

                var certificate = _mapper.Map<VehicleOwnershipCertificate>(dto);

                await _unitOfWork.VehicleOwnershipCertificateRepository.CreateAsync(certificate);

                await _unitOfWork.CompleteAsync(); // Make sure to save changes

                return new ResultMessageDto { Message = "Item is created successfully" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating vehicle ownership certificate for Service Number {ServiceNumber}. Exception: {Message} StackTrace: {StackTrace}", dto.ServiceNumber, ex.Message, ex.StackTrace);

                return new ResultMessageDto { Message = "An error occurred while creating the vehicle ownership certificate." };
            }
        }

        private bool IsValid(VehicleOwnershipCertificateDto dto)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(dto);
            return Validator.TryValidateObject(dto, validationContext, validationResults, true);
        }


        public async Task<ResultMessageDto> Delete(int id)
        {
            var voc = await _unitOfWork.VehicleOwnershipCertificateRepository.GetByIdAsync(id);
            if (voc == null)
            {
                return new ResultMessageDto { Message = "Vehicle ownership certificate not found", Id = id };
            }

            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(voc.VehicleRegistrationId ?? 0);
            if (vehicleRegistration?.IsTransfered == true || vehicleRegistration?.IsInjucted == true)
            {
                return new ResultMessageDto { Message = "This vehicle has already been transferred to another place", Id = id };
            }

            await _unitOfWork.VehicleOwnershipCertificateRepository.DeleteAsync(voc);
            return new ResultMessageDto { Message = "Item is deleted successfully", Id = id };
        }

        public async Task<ResultMessageDto> Edit(VehicleOwnershipCertificateDto dto)
        {
            var voc = await _unitOfWork.VehicleOwnershipCertificateRepository.GetByIdAsync(dto.VehicleOwnershipCertificateId);
            if (voc == null)
            {
                return new ResultMessageDto { Message = "Vehicle ownership certificate not found", Id = dto.VehicleOwnershipCertificateId };
            }

            var vehicleRegistration = await _unitOfWork.VehicleRegistrationRepository.GetByIdAsync(voc.VehicleRegistrationId ?? 0);
            //if ((vehicleRegistration?.IsTransfered == true || vehicleRegistration?.IsInjucted == true) && dto.Lib)
            //{
            //    return new ResultMessageDto { Message = "This vehicle is inactive", Id = dto.VehicleOwnershipCertificateId };
            //}
            if (vehicleRegistration?.IsDeactivated == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently deactivated , so editing Ownership Certificate is not allowed.", Id = dto.VehicleOwnershipCertificateId };

            }
            if (vehicleRegistration?.IsTransfered == true)
            {
                return new ResultMessageDto { Message = "This vehicle is currently Transfered to other place  , so editing Ownership Certificate is not allowed.", Id = dto.VehicleOwnershipCertificateId };

            }
            if (vehicleRegistration?.IsInjucted == true && dto.IsCertificateLost == false)
            {
                return new ResultMessageDto { Message = "This vehicle is currently under Injunction to other place  , so editing Ownership Certificate is not allowed.", Id = dto.VehicleOwnershipCertificateId };

            }
            _mapper.Map(dto, voc);
            await _unitOfWork.VehicleOwnershipCertificateRepository.UpdateAsync(voc);

            return new ResultMessageDto { Message = "Item is updated successfully", Id = voc.VehicleOwnershipCertificateId };
        }

        public async Task<ApiItemResponse<VehicleOwnershipCertificateDto>> GetAll(Pageable pageable)
        {
            var items = await _VehicleOwnershipCertificateRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<VehicleOwnershipCertificateDto>
            {
                Data = _mapper.Map<List<VehicleOwnershipCertificateDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }




        public async Task<List<VehicleOwnershipCertificateDto>> GetFiltered(VehicleRegistrationSearchDto searchDto)
        {
            var entities = await _unitOfWork.VehicleOwnershipCertificateRepository.GetFilteredAsync(searchDto);

            if (entities == null || !entities.Any())
            {
                // Option 1: Log a message
                _logger.LogInformation("No record found for this vehicle");



                return new List<VehicleOwnershipCertificateDto>();
            }

            return _mapper.Map<List<VehicleOwnershipCertificateDto>>(entities);
        }

        public async Task<IReadOnlyList<VehicleOwnershipCertificateDto>> GetDefualList()
        {
            var recentAnnualRegistrations = await _unitOfWork.VehicleOwnershipCertificateRepository.GetMostRecent();

            var list = _mapper.Map<IReadOnlyList<VehicleOwnershipCertificateDto>>(recentAnnualRegistrations);

            return list;
        }


        public async Task<IReadOnlyList<VehicleOwnershipCertificateDto>> GetList()
        {
            var list = _mapper.Map<List<VehicleOwnershipCertificateDto>>(await _unitOfWork.VehicleOwnershipCertificateRepository.GetAsync());
            return list;
        }

        public async Task<IReadOnlyList<VehicleOwnershipCertificateDto>> GetListByVehicleId(int vehicleId)
        {
            var spec = new BaseSpecification<VehicleOwnershipCertificate>(o => o.VehicleRegistrationId == vehicleId);

            var details = _mapper.Map<List<VehicleOwnershipCertificateDto>>(await _unitOfWork.VehicleOwnershipCertificateRepository.ListAsync(spec));
            return details;
        }


        public async Task<ApiItemResponse<VehicleOwnershipCertificateDto>> GetAll(Pageable pageable, int? OwnershipNumber, int? VehiclId, string? CreatedBy, DateTime? date)
        {
            var items = await _unitOfWork.VehicleOwnershipCertificateRepository.GetPageable(pageable, OwnershipNumber, VehiclId, CreatedBy, date);
            var ordersDto = items.Content.Select(p => new VehicleOwnershipCertificateDto
            {
                VehicleOwnershipCertificateId = p.VehicleOwnershipCertificateId,

                CreatedBy = p.CreatedBy,
                IssueDate = p.IssueDate,
                VehicleRegistrationId = p.VehicleRegistrationId??0,
                VehicleTypeId = p.VehicleTypeId,
                IsPrintApproved=p.IsPrintApproved,
                BodyTypeId = p.BodyTypeId,
                MajorId = p.MajorId,
                CountryMadeId = p.CountryMadeId,
                ServiceTypeId = p.ServiceTypeId,
                VehiclePlateCategoryId = p.VehiclePlateCategoryId,
                OwnerId = p.OwnerId,
                CountryId = p.CountryId,
                ZoneId = p.ZoneId,
                RegionId = p.RegionId,
               VehicleInspectionId =p.VehicleInspectionId,
               WeredaId = p.WeredaId,
               PlateNumberIssuanceId = p.PlateNumberIssuanceId


            })
                .ToList();
            var apiItemResponse = new ApiItemResponse<VehicleOwnershipCertificateDto>
            {
                //Data = _mapper.Map<List<PaymentOrderDto>>(items.Content),
                Data = ordersDto,
                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }


       


        public async Task<VehicleOwnershipCertificateDto> GetCurrentCertificate(int vehicleId)
        {
            var spec = new BaseSpecification<VehicleOwnershipCertificate>(o => o.VehicleRegistrationId == vehicleId);
            var platess = await _unitOfWork.VehicleOwnershipCertificateRepository.ListAsync(spec);

            var currentplate = platess.MaxBy(o => o.VehicleOwnershipCertificateId);
            if (currentplate == null)
            {
                return new VehicleOwnershipCertificateDto(); // Return empty object instead of null
            }

            return _mapper.Map<VehicleOwnershipCertificateDto>(currentplate);
        }


        public async Task<ApiDetailResponse<VehicleOwnershipCertificateDto>> GetById(int id)
        {
            var item = await _unitOfWork.VehicleOwnershipCertificateRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<VehicleOwnershipCertificateDto>
            {
                Data = _mapper.Map<VehicleOwnershipCertificateDto>(item)
            };

            return apiItemResponse;
        }

        // Uncomment and implement other methods as needed
        // public ApiDetailResponse<List<LookUpReadModel>> GetVehicleOwnershipCertificates(string language)
        // {
        //     try
        //     {
        //         var ho = _lookUpRepository.GetVehicleOwnershipCertificates(language);
        //         var how = _mapper.Map<List<LookUpReadModel>>(ho);
        //         var apiItemResponse = new ApiDetailResponse<List<LookUpReadModel>>
        //         {
        //             Data = how
        //         };
        //         return apiItemResponse;
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new Exception(ex.Message);
        //     }
        // }
    }
}
