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
	public class AreaofWorkService : IAreaofWorkService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IAreaofWorkRepository _AreaofWorkRepository;

		public AreaofWorkService(IUnitOfWork unitOfWork, IMapper mapper, IAreaofWorkRepository AreaofWorkRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_AreaofWorkRepository = AreaofWorkRepository;
		}


		public async Task<ResultMessageDto> Create(AreaofWorkDto dto)
		{
			var f = _mapper.Map<AreaofWork>(dto);
			await _unitOfWork.AreaofWorkRepository.CreateAsync(f);

			return new ResultMessageDto() { Message = "Item is created successfully" };
		}

		public async Task<ResultMessageDto> Delete(int id)
		{
			var ac = await _unitOfWork.AreaofWorkRepository.GetByIdAsync(id);

			if (ac != null)
			{
				await _unitOfWork.AreaofWorkRepository.DeleteAsync(ac);
			}
			return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
		}

		public async Task<ResultMessageDto> Edit(AreaofWorkDto dto)
		{
			var ac = await _unitOfWork.AreaofWorkRepository.GetByIdAsync(dto.AreaofWorkId);

			if (ac != null)
			{
				_mapper.Map(dto, ac);
				await _unitOfWork.AreaofWorkRepository.UpdateAsync(ac);
			}
			return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.AreaofWorkId };
		}

		public async Task<ApiItemResponse<AreaofWorkDto>> GetAll(Pageable pageable)
		{

			var items = await _AreaofWorkRepository.GetPageable(pageable);

			var apiItemResponse = new ApiItemResponse<AreaofWorkDto>
			{
				Data = _mapper.Map<List<AreaofWorkDto>>(items.Content),

				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}

		public async Task<IReadOnlyList<AreaofWorkDto>> GetList()
		{
			var list = _mapper.Map<List<AreaofWorkDto>>(await _unitOfWork.AreaofWorkRepository.GetAsync());
			return list;
		}

		public async Task<ApiDetailResponse<AreaofWorkDto>> GetById(int id)
		{
			var item = await _unitOfWork.AreaofWorkRepository.GetByIdAsync(id);

			var apiItemResponse = new ApiDetailResponse<AreaofWorkDto>
			{
				Data = _mapper.Map<AreaofWorkDto>(item)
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
