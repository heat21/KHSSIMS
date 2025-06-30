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
	public class ManPowerService : IManPowerService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IManPowerRepository _ManPowerRepository;

		public ManPowerService(IUnitOfWork unitOfWork, IMapper mapper, IManPowerRepository ManPowerRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_ManPowerRepository = ManPowerRepository;
		}


		public async Task<ResultMessageDto> Create(ManPowerDto dto)
		{
			var f = _mapper.Map<ManPower>(dto);
			await _unitOfWork.ManPowerRepository.CreateAsync(f);

			return new ResultMessageDto() { Message = "Item is created successfully" };
		}

		public async Task<ResultMessageDto> Delete(int id)
		{
			var ac = await _unitOfWork.ManPowerRepository.GetByIdAsync(id);

			if (ac != null)
			{
				await _unitOfWork.ManPowerRepository.DeleteAsync(ac);
			}
			return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
		}

		public async Task<ResultMessageDto> Edit(ManPowerDto dto)
		{
			var ac = await _unitOfWork.ManPowerRepository.GetByIdAsync(dto.ManPowerId);

			if (ac != null)
			{
				_mapper.Map(dto, ac);
				await _unitOfWork.ManPowerRepository.UpdateAsync(ac);
			}
			return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ManPowerId };
		}

		public async Task<ApiItemResponse<ManPowerDto>> GetAll(Pageable pageable)
		{

			var items = await _ManPowerRepository.GetPageable(pageable);

			var apiItemResponse = new ApiItemResponse<ManPowerDto>
			{
				Data = _mapper.Map<List<ManPowerDto>>(items.Content),

				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}

		public async Task<IReadOnlyList<ManPowerDto>> GetList()
		{
			var list = _mapper.Map<List<ManPowerDto>>(await _unitOfWork.ManPowerRepository.GetAsync());
			return list;
		}

		public async Task<ApiDetailResponse<ManPowerDto>> GetById(int id)
		{
			var item = await _unitOfWork.ManPowerRepository.GetByIdAsync(id);

			var apiItemResponse = new ApiDetailResponse<ManPowerDto>
			{
				Data = _mapper.Map<ManPowerDto>(item)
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
