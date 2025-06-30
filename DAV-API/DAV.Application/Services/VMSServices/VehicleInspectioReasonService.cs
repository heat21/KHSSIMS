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
	public class VehicleInspectionReasonService : IVehicleInspectionReasonService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IVehicleInspectionReasonRepository _VehicleInspectionReasonRepository;

		public VehicleInspectionReasonService(IUnitOfWork unitOfWork, IMapper mapper, IVehicleInspectionReasonRepository VehicleInspectionReasonRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_VehicleInspectionReasonRepository = VehicleInspectionReasonRepository;
		}


		public async Task<ResultMessageDto> Create(VehicleInspectionReasonDto dto)
		{
			var f = _mapper.Map<VehicleInspectionReason>(dto);
			await _unitOfWork.VehicleInspectionReasonRepository.CreateAsync(f);

			return new ResultMessageDto() { Message = "Item is created successfully" };
		}

		public async Task<ResultMessageDto> Delete(int id)
		{
			var vi = await _unitOfWork.VehicleInspectionReasonRepository.GetByIdAsync(id);

			if (vi != null)
			{
				await _unitOfWork.VehicleInspectionReasonRepository.DeleteAsync(vi);
			}
			return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
		}

		public async Task<ResultMessageDto> Edit(VehicleInspectionReasonDto dto)
		{
			var vi = await _unitOfWork.VehicleInspectionReasonRepository.GetByIdAsync(dto.VehicleInspectionReasonId);

			if (vi != null)
			{
				_mapper.Map(dto, vi);
				await _unitOfWork.VehicleInspectionReasonRepository.UpdateAsync(vi);
			}
			return new ResultMessageDto() { Message = "Item is updated successfully", Id = vi.VehicleInspectionReasonId };
		}

		public async Task<ApiItemResponse<VehicleInspectionReasonDto>> GetAll(Pageable pageable)
		{

			var items = await _VehicleInspectionReasonRepository.GetPageable(pageable);

			var apiItemResponse = new ApiItemResponse<VehicleInspectionReasonDto>
			{
				Data = _mapper.Map<List<VehicleInspectionReasonDto>>(items.Content),

				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}

		public async Task<IReadOnlyList<VehicleInspectionReasonDto>> GetList()
		{
			var list = _mapper.Map<List<VehicleInspectionReasonDto>>(await _unitOfWork.VehicleInspectionReasonRepository.GetAsync());
			return list;
		}

		public async Task<ApiDetailResponse<VehicleInspectionReasonDto>> GetById(int id)
		{
			var item = await _unitOfWork.VehicleInspectionReasonRepository.GetByIdAsync(id);

			var apiItemResponse = new ApiDetailResponse<VehicleInspectionReasonDto>
			{
				Data = _mapper.Map<VehicleInspectionReasonDto>(item)
			};

			return apiItemResponse;
		}

		//public ApiDetailResponse<List<LookUpReadModel>> GetVehicleInspectionReasons(string language)
		//{
		//    try
		//    {
		//        var ho = _lookUpRepository.GetVehicleInspectionReasons(language);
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
