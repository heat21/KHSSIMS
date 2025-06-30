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
    public class VehicleTypeService : IVehicleTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IVehicleTypeRepository _vehicleTypeRepository;

        public VehicleTypeService(IUnitOfWork unitOfWork, IMapper mapper, IVehicleTypeRepository vehicleTypeRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _vehicleTypeRepository = vehicleTypeRepository;
        }


        public async Task<ResultMessageDto> Create(VehicleTypeDto dto)
        {
            var f = _mapper.Map<VehicleType>(dto);
            await _unitOfWork.VehicleTypeRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var vt = await _unitOfWork.VehicleTypeRepository.GetByIdAsync(id);

            if (vt != null)
            {
                await _unitOfWork.VehicleTypeRepository.DeleteAsync(vt);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(VehicleTypeDto dto)
        {
            var vt = await _unitOfWork.VehicleTypeRepository.GetByIdAsync(dto.VehicleTypeId);

            if (vt != null)
            {
                _mapper.Map(dto, vt);
                await _unitOfWork.VehicleTypeRepository.UpdateAsync(vt);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = vt.VehicleTypeId };
        }

        public async Task<ApiItemResponse<VehicleTypeDto>> GetAll(Pageable pageable)
        {

            var items = await _vehicleTypeRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<VehicleTypeDto>
            {
                Data = _mapper.Map<List<VehicleTypeDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<VehicleTypeDto>> GetList()
        {
            var list = _mapper.Map<List<VehicleTypeDto>>(await _unitOfWork.VehicleTypeRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<VehicleTypeDto>> GetById(int id)
        {
            var item = await _unitOfWork.VehicleTypeRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<VehicleTypeDto>
            {
                Data = _mapper.Map<VehicleTypeDto>(item)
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
