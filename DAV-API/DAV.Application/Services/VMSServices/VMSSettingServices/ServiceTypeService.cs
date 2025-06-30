using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;

namespace DAV.Application.Services.VMSServices.VMSSettingServices
{
    public class ServiceTypeService : IServiceTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IServiceTypeRepository _serviceTypeRepository;

        public ServiceTypeService(IUnitOfWork unitOfWork, IMapper mapper, IServiceTypeRepository serviceTypeRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _serviceTypeRepository = serviceTypeRepository;
        }


        public async Task<ResultMessageDto> Create(ServiceTypeDto dto)
        {
            var f = _mapper.Map<ServiceType>(dto);
            await _unitOfWork.ServiceTypeRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var st = await _unitOfWork.ServiceTypeRepository.GetByIdAsync(id);

            if (st != null)
            {
                await _unitOfWork.ServiceTypeRepository.DeleteAsync(st);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ServiceTypeDto dto)
        {
            var st = await _unitOfWork.ServiceTypeRepository.GetByIdAsync(dto.ServiceTypeId);

            if (st != null)
            {
                _mapper.Map(dto, st);
                await _unitOfWork.ServiceTypeRepository.UpdateAsync(st);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = st.ServiceTypeId };
        }

        public async Task<ApiItemResponse<ServiceTypeDto>> GetAll(Pageable pageable)
        {

            var items = await _serviceTypeRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ServiceTypeDto>
            {
                Data = _mapper.Map<List<ServiceTypeDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<ServiceTypeDto>> GetList()
        {
            var list = _mapper.Map<List<ServiceTypeDto>>(await _unitOfWork.ServiceTypeRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<ServiceTypeDto>> GetById(int id)
        {
            var item = await _unitOfWork.ServiceTypeRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ServiceTypeDto>
            {
                Data = _mapper.Map<ServiceTypeDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetvehicleRegistrations(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetvehicleRegistrations(language);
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
