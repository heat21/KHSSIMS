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
    public class VehiclePlateCategoryService : IVehiclePlateCategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IVehiclePlateCategoryRepository _vehiclePlateCategoryRepository;

        public VehiclePlateCategoryService(IUnitOfWork unitOfWork, IMapper mapper, IVehiclePlateCategoryRepository vehiclePlateCategoryRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _vehiclePlateCategoryRepository = vehiclePlateCategoryRepository;
        }


        public async Task<ResultMessageDto> Create(VehiclePlateCategoryDto dto)
        {
            var f = _mapper.Map<VehiclePlateCategory>(dto);
            await _unitOfWork.VehiclePlateCategoryRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var vpc = await _unitOfWork.VehiclePlateCategoryRepository.GetByIdAsync(id);

            if (vpc != null)
            {
                await _unitOfWork.VehiclePlateCategoryRepository.DeleteAsync(vpc);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(VehiclePlateCategoryDto dto)
        {
            var vpc = await _unitOfWork.VehiclePlateCategoryRepository.GetByIdAsync(dto.VehiclePlateCategoryId);

            if (vpc != null)
            {
                _mapper.Map(dto, vpc);
                await _unitOfWork.VehiclePlateCategoryRepository.UpdateAsync(vpc);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = vpc.VehiclePlateCategoryId };
        }

        public async Task<ApiItemResponse<VehiclePlateCategoryDto>> GetAll(Pageable pageable)
        {

            var items = await _vehiclePlateCategoryRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<VehiclePlateCategoryDto>
            {
                Data = _mapper.Map<List<VehiclePlateCategoryDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<VehiclePlateCategoryDto>> GetList()
        {
            var list = _mapper.Map<List<VehiclePlateCategoryDto>>(await _unitOfWork.VehiclePlateCategoryRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<VehiclePlateCategoryDto>> GetById(int id)
        {
            var item = await _unitOfWork.VehiclePlateCategoryRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<VehiclePlateCategoryDto>
            {
                Data = _mapper.Map<VehiclePlateCategoryDto>(item)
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
