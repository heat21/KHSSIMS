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
    public class VehicleInjunctionReasonService : IVehicleInjunctionReasonService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IVehicleInjunctionReasonRepository _VehicleInjunctionReasonRepository;

        public VehicleInjunctionReasonService(IUnitOfWork unitOfWork, IMapper mapper, IVehicleInjunctionReasonRepository VehicleInjunctionReasonRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _VehicleInjunctionReasonRepository = VehicleInjunctionReasonRepository;
        }


        public async Task<ResultMessageDto> Create(VehicleInjunctionReasonDto dto)
        {
            var f = _mapper.Map<VehicleInjunctionReason>(dto);
            await _unitOfWork.VehicleInjunctionReasonRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var vir = await _unitOfWork.VehicleInjunctionReasonRepository.GetByIdAsync(id);

            if (vir != null)
            {
                await _unitOfWork.VehicleInjunctionReasonRepository.DeleteAsync(vir);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(VehicleInjunctionReasonDto dto)
        {
            var vir = await _unitOfWork.VehicleInjunctionReasonRepository.GetByIdAsync(dto.VehicleInjunctionReasonId);

            if (vir != null)
            {
                _mapper.Map(dto, vir);
                await _unitOfWork.VehicleInjunctionReasonRepository.UpdateAsync(vir);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = vir.VehicleInjunctionReasonId };
        }

        public async Task<ApiItemResponse<VehicleInjunctionReasonDto>> GetAll(Pageable pageable)
        {

            var items = await _VehicleInjunctionReasonRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<VehicleInjunctionReasonDto>
            {
                Data = _mapper.Map<List<VehicleInjunctionReasonDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<VehicleInjunctionReasonDto>> GetList()
        {
            var list = _mapper.Map<List<VehicleInjunctionReasonDto>>(await _unitOfWork.VehicleInjunctionReasonRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<VehicleInjunctionReasonDto>> GetById(int id)
        {
            var item = await _unitOfWork.VehicleInjunctionReasonRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<VehicleInjunctionReasonDto>
            {
                Data = _mapper.Map<VehicleInjunctionReasonDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetVehicleInjunctionReasons(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetVehicleInjunctionReasons(language);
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
