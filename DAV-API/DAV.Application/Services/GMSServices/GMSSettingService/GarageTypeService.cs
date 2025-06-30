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
using DAV.Domain.Models.GMSSetting;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.GMS;
using DAV.Infrastructure.Persistence.Repositories.GMS;
using DAV.Infrastructure.Persistence.Repositories.GMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.GMSServices
{
	public class GarageTypeService : IGarageTypeService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IGarageTypeRepository _GarageTypeRepository;

		public GarageTypeService(IUnitOfWork unitOfWork, IMapper mapper, IGarageTypeRepository GarageTypeRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_GarageTypeRepository = GarageTypeRepository;
		}


		public async Task<ResultMessageDto> Create(GarageTypeDto dto)
		{
			var f = _mapper.Map<GarageType>(dto);
			await _unitOfWork.GarageTypeRepository.CreateAsync(f);

			return new ResultMessageDto() { Message = "Item is created successfully" };
		}

		public async Task<ResultMessageDto> Delete(int id)
		{
			var ac = await _unitOfWork.GarageTypeRepository.GetByIdAsync(id);

			if (ac != null)
			{
				await _unitOfWork.GarageTypeRepository.DeleteAsync(ac);
			}
			return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
		}

		public async Task<ResultMessageDto> Edit(GarageTypeDto dto)
		{
			var ac = await _unitOfWork.GarageTypeRepository.GetByIdAsync(dto.GarageTypeId);

			if (ac != null)
			{
				_mapper.Map(dto, ac);
				await _unitOfWork.GarageTypeRepository.UpdateAsync(ac);
			}
			return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.GarageTypeId };
		}

		public async Task<ApiItemResponse<GarageTypeDto>> GetAll(Pageable pageable)
		{

			var items = await _GarageTypeRepository.GetPageable(pageable);

			var apiItemResponse = new ApiItemResponse<GarageTypeDto>
			{
				Data = _mapper.Map<List<GarageTypeDto>>(items.Content),

				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}

		public async Task<IReadOnlyList<GarageTypeDto>> GetList()
		{
			var list = _mapper.Map<List<GarageTypeDto>>(await _unitOfWork.GarageTypeRepository.GetAsync());
			return list;
		}

		public async Task<ApiDetailResponse<GarageTypeDto>> GetById(int id)
		{
			var item = await _unitOfWork.GarageTypeRepository.GetByIdAsync(id);

			var apiItemResponse = new ApiDetailResponse<GarageTypeDto>
			{
				Data = _mapper.Map<GarageTypeDto>(item)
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
