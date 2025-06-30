using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Application.Services.VMSServices;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.GMS;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.GMS;
using DAV.Infrastructure.Persistence.Repositories.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.GMSServices
{
    public class InspectionInstitutionRegistrationService : IInspectionInstitutionRegistrationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IInspectionInstitutionRegistrationRepository _InspectionInstitutionRegistrationRepository;

        public InspectionInstitutionRegistrationService(IUnitOfWork unitOfWork, IMapper mapper, IInspectionInstitutionRegistrationRepository InspectionInstitutionRegistrationRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _InspectionInstitutionRegistrationRepository = InspectionInstitutionRegistrationRepository;
        }

        public async Task<ApiItemResponse<InspectionInstitutionRegistrationDto>> GetAll(Pageable pageable, string? garatype, string? phonenumber, string? name)
        {
            var items = await _unitOfWork.InspectionInstitutionRegistrationRepository.GetPageable(pageable, garatype, phonenumber, name);
            var ordersDto = items.Content.Select(p => new InspectionInstitutionRegistrationDto
            {
                GarageType = p.GarageType,
                InspectionInstitutionName = p.InspectionInstitutionName,
                InspectionInstitutionRegistrationId =p.InspectionInstitutionRegistrationId,
                LocalLanguageInspectionInstitutionName = p.LocalLanguageInspectionInstitutionName,
                ManPower = p.ManPower,
                Material = p.Material,
                AreaofWork = p.AreaofWork,
                PhoneNumber1 =p.PhoneNumber1
                
            })
                .ToList();
            var apiItemResponse = new ApiItemResponse<InspectionInstitutionRegistrationDto>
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
        public async Task<ResultMessageDto> Create(InspectionInstitutionRegistrationDto dto)
        {
            var f = _mapper.Map<InspectionInstitutionRegistration>(dto);
            await _unitOfWork.InspectionInstitutionRegistrationRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.InspectionInstitutionRegistrationRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.InspectionInstitutionRegistrationRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(InspectionInstitutionRegistrationDto dto)
        {
            var ac = await _unitOfWork.InspectionInstitutionRegistrationRepository.GetByIdAsync(dto.InspectionInstitutionRegistrationId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.InspectionInstitutionRegistrationRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.InspectionInstitutionRegistrationId };
        }

        public async Task<ApiItemResponse<InspectionInstitutionRegistrationDto>> GetAll(Pageable pageable)
        {

            var items = await _InspectionInstitutionRegistrationRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<InspectionInstitutionRegistrationDto>
            {
                Data = _mapper.Map<List<InspectionInstitutionRegistrationDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<InspectionInstitutionRegistrationDto>> GetList()
        {
            var list = _mapper.Map<List<InspectionInstitutionRegistrationDto>>(await _unitOfWork.InspectionInstitutionRegistrationRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<InspectionInstitutionRegistrationDto>> GetById(int id)
        {
            var item = await _unitOfWork.InspectionInstitutionRegistrationRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<InspectionInstitutionRegistrationDto>
            {
                Data = _mapper.Map<InspectionInstitutionRegistrationDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetInspectionInstitutionRegistrations(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetInspectionInstitutionRegistrations(language);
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
