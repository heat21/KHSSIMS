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
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.Settings;
using DAV.Domain.Models.Settings;
using DAV.Domain.Specifications;

namespace DAV.Application.Services.VMSServices.VMSSettingServices
{
    public class VehicleModelService : IVehicleModelService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IVehicleModelRepository _vehicleModelRepository;

        public VehicleModelService(IUnitOfWork unitOfWork, IMapper mapper, IVehicleModelRepository vehicleModelRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _vehicleModelRepository = vehicleModelRepository;
        }


        public async Task<ResultMessageDto> Create(VehicleModelDto dto)
        {
            var f = _mapper.Map<VehicleModel>(dto);
            await _unitOfWork.VehicleModelRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }
        public async Task<ResultMessageDto> BatchUpdateInspections(VehicleModelDto dto)
        {
            var vm = await _unitOfWork.VehicleModelRepository.GetByIdAsync(dto.VehicleModelId);
            int affectedRecords = 0;
            if (vm != null)
            {
               affectedRecords= await _unitOfWork.VehicleModelRepository.BatchUpdateRelatedInspection(vm);
            }
            return new ResultMessageDto() { Message = $"Operation Completed. {affectedRecords} inspection records affected.", Id = vm?.VehicleModelId ?? 0 };
        }
        public async Task<ResultMessageDto> Delete(int id)
        {
            var vm = await _unitOfWork.VehicleModelRepository.GetByIdAsync(id);

            if (vm != null)
            {
                await _unitOfWork.VehicleModelRepository.DeleteAsync(vm);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(VehicleModelDto dto)
        {
            var vm = await _unitOfWork.VehicleModelRepository.GetByIdAsync(dto.VehicleModelId);

            if (vm != null)
            {
                _mapper.Map(dto, vm);
                await _unitOfWork.VehicleModelRepository.UpdateAsync(vm);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = vm.VehicleModelId };
        }

        public async Task<ApiItemResponse<VehicleModelDto>> GetAll(Pageable pageable)
        {

            var items = await _vehicleModelRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<VehicleModelDto>
            {
                Data = _mapper.Map<List<VehicleModelDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<VehicleModelDto>> GetList()
        {
            var list = _mapper.Map<List<VehicleModelDto>>(await _unitOfWork.VehicleModelRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<VehicleModelDto>> GetById(int id)
        {
            var item = await _unitOfWork.VehicleModelRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<VehicleModelDto>
            {
                Data = _mapper.Map<VehicleModelDto>(item)
            };

            return apiItemResponse;
        }
		public async Task<IReadOnlyList<VehicleModelDto>> GetListById(int id)
		{
			var list = new List<VehicleModelDto>();
			var item = await _unitOfWork.VehicleModelRepository.GetByIdAsync(id);
			if (item is not null)
			{
				var data = _mapper.Map<VehicleModelDto>(item);
				list.Add(data);
			}
			return list;
		}
        public async Task<ApiItemResponse<VehicleModelDto>> GetAll(Pageable pageable, int? modelid, string? model)
        {
            var items = await _unitOfWork.VehicleModelRepository.GetPageable(pageable, modelid, model);
            var ordersDto = items.Content.Select(p => new VehicleModelDto
            {
                VehicleModelId = p.VehicleModelId,

                Model = p.Model,
                FuelType = p.FuelType,
                ManfacturerFactory = p.ManfacturerFactory,
              EngineCapacity =p.EngineCapacity,
                HorsePower = p.HorsePower,
                DrivingType = p.DrivingType,
                MarshType = p.MarshType




            })
                .ToList();
            var apiItemResponse = new ApiItemResponse<VehicleModelDto>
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
        public async Task<IReadOnlyList<VehicleModelDto>> GetListByName(string name)
		{
			var spec = new BaseSpecification<VehicleModel>(od => od.Model.Contains(name));

			var models = _mapper.Map<List<VehicleModelDto>>(await _unitOfWork.VehicleModelRepository.ListAsync(spec));
			return models;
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
