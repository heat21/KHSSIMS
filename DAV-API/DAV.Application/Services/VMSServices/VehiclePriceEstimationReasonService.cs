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
    public class VehiclePriceEstimationReasonService : IVehiclePriceEstimationReasonService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IVehiclePriceEstimationReasonRepository _vehiclePriceEstimationReasonRepository;

        public VehiclePriceEstimationReasonService(IUnitOfWork unitOfWork, IMapper mapper, IVehiclePriceEstimationReasonRepository vehiclePriceEstimationReasonRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _vehiclePriceEstimationReasonRepository = vehiclePriceEstimationReasonRepository;
        }


        public async Task<ResultMessageDto> Create(VehiclePriceEstimationReasonDto dto)
        {
            var f = _mapper.Map<VehiclePriceEstimationReason>(dto);
            await _unitOfWork.VehiclePriceEstimationReasonRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ver = await _unitOfWork.VehiclePriceEstimationReasonRepository.GetByIdAsync(id);

            if (ver != null)
            {
                await _unitOfWork.VehiclePriceEstimationReasonRepository.DeleteAsync(ver);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(VehiclePriceEstimationReasonDto dto)
        {
            var ver = await _unitOfWork.VehiclePriceEstimationReasonRepository.GetByIdAsync(dto.VehiclePriceEstimationReasonId);

            if (ver != null)
            {
                _mapper.Map(dto, ver);
                await _unitOfWork.VehiclePriceEstimationReasonRepository.UpdateAsync(ver);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ver.VehiclePriceEstimationReasonId };
        }

        public async Task<ApiItemResponse<VehiclePriceEstimationReasonDto>> GetAll(Pageable pageable)
        {

            var items = await _vehiclePriceEstimationReasonRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<VehiclePriceEstimationReasonDto>
            {
                Data = _mapper.Map<List<VehiclePriceEstimationReasonDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<VehiclePriceEstimationReasonDto>> GetList()
        {
            var list = _mapper.Map<List<VehiclePriceEstimationReasonDto>>(await _unitOfWork.VehiclePriceEstimationReasonRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<VehiclePriceEstimationReasonDto>> GetById(int id)
        {
            var item = await _unitOfWork.VehiclePriceEstimationReasonRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<VehiclePriceEstimationReasonDto>
            {
                Data = _mapper.Map<VehiclePriceEstimationReasonDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetvehiclePriceEstimationReasons(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetvehiclePriceEstimationReasons(language);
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
