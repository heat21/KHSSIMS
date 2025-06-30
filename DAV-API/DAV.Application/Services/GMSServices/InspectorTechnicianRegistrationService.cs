using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GMS;
using DAV.Application.Services.GMServices;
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
    public class InspectorTechnicianRegistrationService : IInspectorTechnicianRegistrationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IInspectorTechnicianRegistrationRepository _InspectorTechnicianRegistrationRepository;

        public InspectorTechnicianRegistrationService(IUnitOfWork unitOfWork, IMapper mapper, IInspectorTechnicianRegistrationRepository InspectorTechnicianRegistrationRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _InspectorTechnicianRegistrationRepository = InspectorTechnicianRegistrationRepository;
        }


        public async Task<ResultMessageDto> Create(InspectorTechnicianRegistrationDto dto)
        {
            var f = _mapper.Map<InspectorTechnicianRegistration>(dto);
            await _unitOfWork.InspectorTechnicianRegistrationRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.InspectorTechnicianRegistrationRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.InspectorTechnicianRegistrationRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(InspectorTechnicianRegistrationDto dto)
        {
            var ac = await _unitOfWork.InspectorTechnicianRegistrationRepository.GetByIdAsync(dto.InspectorTechnicianRegistrationId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.InspectorTechnicianRegistrationRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.InspectorTechnicianRegistrationId };
        }

        public async Task<ApiItemResponse<InspectorTechnicianRegistrationDto>> GetAll(Pageable pageable)
        {

            var items = await _InspectorTechnicianRegistrationRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<InspectorTechnicianRegistrationDto>
            {
                Data = _mapper.Map<List<InspectorTechnicianRegistrationDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<InspectorTechnicianRegistrationDto>> GetList()
        {
            var list = _mapper.Map<List<InspectorTechnicianRegistrationDto>>(await _unitOfWork.InspectorTechnicianRegistrationRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<InspectorTechnicianRegistrationDto>> GetById(int id)
        {
            var item = await _unitOfWork.InspectorTechnicianRegistrationRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<InspectorTechnicianRegistrationDto>
            {
                Data = _mapper.Map<InspectorTechnicianRegistrationDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetInspectorTechnicianRegistrations(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetInspectorTechnicianRegistrations(language);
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
