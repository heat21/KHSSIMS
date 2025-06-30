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
	public class MaterialService : IMaterialService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IMaterialRepository _MaterialRepository;

		public MaterialService(IUnitOfWork unitOfWork, IMapper mapper, IMaterialRepository MaterialRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_MaterialRepository = MaterialRepository;
		}


		public async Task<ResultMessageDto> Create(MaterialDto dto)
		{
			var f = _mapper.Map<Material>(dto);
			await _unitOfWork.MaterialRepository.CreateAsync(f);

			return new ResultMessageDto() { Message = "Item is created successfully" };
		}

		public async Task<ResultMessageDto> Delete(int id)
		{
			var ac = await _unitOfWork.MaterialRepository.GetByIdAsync(id);

			if (ac != null)
			{
				await _unitOfWork.MaterialRepository.DeleteAsync(ac);
			}
			return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
		}

		public async Task<ResultMessageDto> Edit(MaterialDto dto)
		{
			var ac = await _unitOfWork.MaterialRepository.GetByIdAsync(dto.MaterialId);

			if (ac != null)
			{
				_mapper.Map(dto, ac);
				await _unitOfWork.MaterialRepository.UpdateAsync(ac);
			}
			return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.MaterialId };
		}

		public async Task<ApiItemResponse<MaterialDto>> GetAll(Pageable pageable)
		{

			var items = await _MaterialRepository.GetPageable(pageable);

			var apiItemResponse = new ApiItemResponse<MaterialDto>
			{
				Data = _mapper.Map<List<MaterialDto>>(items.Content),

				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}

		public async Task<IReadOnlyList<MaterialDto>> GetList()
		{
			var list = _mapper.Map<List<MaterialDto>>(await _unitOfWork.MaterialRepository.GetAsync());
			return list;
		}

		public async Task<ApiDetailResponse<MaterialDto>> GetById(int id)
		{
			var item = await _unitOfWork.MaterialRepository.GetByIdAsync(id);

			var apiItemResponse = new ApiDetailResponse<MaterialDto>
			{
				Data = _mapper.Map<MaterialDto>(item)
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
