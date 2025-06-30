using AutoMapper;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.VMSServices
{
    public class DutyFreeVehicleServiceService : IDutyFreeVehicleServiceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IDutyFreeVehicleServiceRepository _DutyFreeVehicleServiceRepository;

        public DutyFreeVehicleServiceService(IUnitOfWork unitOfWork, IMapper mapper, IDutyFreeVehicleServiceRepository DutyFreeVehicleServiceRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _DutyFreeVehicleServiceRepository = DutyFreeVehicleServiceRepository;
        }


        public async Task<ResultMessageDto> Create(DutyFreeVehicleServiceDto dto)
        {
            var f = _mapper.Map<DutyFreeVehicleService>(dto);
            await _unitOfWork.DutyFreeVehicleServiceRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var dfvs = await _unitOfWork.DutyFreeVehicleServiceRepository.GetByIdAsync(id);

            if (dfvs != null)
            {
                await _unitOfWork.DutyFreeVehicleServiceRepository.DeleteAsync(dfvs);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(DutyFreeVehicleServiceDto dto)
        {
            var dfvs = await _unitOfWork.DutyFreeVehicleServiceRepository.GetByIdAsync(dto.DutyFreeVehicleServiceId);

            if (dfvs != null)
            {
                _mapper.Map(dto, dfvs);
                await _unitOfWork.DutyFreeVehicleServiceRepository.UpdateAsync(dfvs);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = dfvs.DutyFreeVehicleServiceId };
        }

        public async Task<ApiItemResponse<DutyFreeVehicleServiceDto>> GetAll(Pageable pageable)
        {

            var items = await _DutyFreeVehicleServiceRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<DutyFreeVehicleServiceDto>
            {
                Data = _mapper.Map<List<DutyFreeVehicleServiceDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<DutyFreeVehicleServiceDto>> GetList()
        {
            var list = _mapper.Map<List<DutyFreeVehicleServiceDto>>(await _unitOfWork.DutyFreeVehicleServiceRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<DutyFreeVehicleServiceDto>> GetById(int id)
        {
            var item = await _unitOfWork.DutyFreeVehicleServiceRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<DutyFreeVehicleServiceDto>
            {
                Data = _mapper.Map<DutyFreeVehicleServiceDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetDutyFreeVehicleServices(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetDutyFreeVehicleServices(language);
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
