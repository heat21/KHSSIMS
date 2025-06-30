using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.VMS;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Repositories.VMS.VMSSetting;
using DAV.Infrastructure.Persistence.Repositories.VMS;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace DAV.Application.Services.VMSServices 
{ 
    public class InspectorRegistrationService : IInspectorRegistrationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IInspectorRegistrationRepository _InspectorRegistrationRepository;

        public InspectorRegistrationService(IUnitOfWork unitOfWork, IMapper mapper, IInspectorRegistrationRepository InspectorRegistrationRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _InspectorRegistrationRepository = InspectorRegistrationRepository;
        }


        public async Task<ResultMessageDto> Create(InspectorRegistrationDto dto)
        {
            var f = _mapper.Map<InspectorRegistration>(dto);
            await _unitOfWork.InspectorRegistrationRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.InspectorRegistrationRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.InspectorRegistrationRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(InspectorRegistrationDto dto)
        {
            var ac = await _unitOfWork.InspectorRegistrationRepository.GetByIdAsync(dto.InspectorRegistrationId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.InspectorRegistrationRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.InspectorRegistrationId };
        }

        public async Task<ApiItemResponse<InspectorRegistrationDto>> GetAll(Pageable pageable)
        {

            var items = await _InspectorRegistrationRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<InspectorRegistrationDto>
            {
                Data = _mapper.Map<List<InspectorRegistrationDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<InspectorRegistrationDto>> GetList()
        {
            var list = _mapper.Map<List<InspectorRegistrationDto>>(await _unitOfWork.InspectorRegistrationRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<InspectorRegistrationDto>> GetById(int id)
        {
            var item = await _unitOfWork.InspectorRegistrationRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<InspectorRegistrationDto>
            {
                Data = _mapper.Map<InspectorRegistrationDto>(item)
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
