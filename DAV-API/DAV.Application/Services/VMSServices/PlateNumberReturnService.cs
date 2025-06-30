using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.VMS;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.VMS;
using DAV.Infrastructure.Persistence.Repositories.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Infrastructure.Persistence.Repositories.VMS.VMSSetting;
using DAV.Domain.Repositories.VMS.VMSSetting;

namespace DAV.Application.Services.VMSServices
{
	public class PlateNumberReturnService : IPlateNumberReturnService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IPlateNumberReturnRepository _plateNumberReturnRepository;
		private readonly IVehiclePlateCategoryRepository _vehiclePlateCategoryRepository;

		public PlateNumberReturnService(IUnitOfWork unitOfWork, IMapper mapper, IPlateNumberReturnRepository plateNumberReturnRepository, IVehiclePlateCategoryRepository vehiclePlateCategoryRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_plateNumberReturnRepository = plateNumberReturnRepository;
		}

		public async Task<ResultMessageDto> Create(PlateNumberReturnDto dto)
		{
			// Map the PlateNumberReturnDto to PlateNumberReturn entity
			var plateNumberReturn = _mapper.Map<PlateNumberReturn>(dto);

			// Retrieve the VehiclePlateCategoryDto from the dto
			var vehiclePlateCategoryDto = dto.VehiclePlateCategory;

			if (vehiclePlateCategoryDto != null)
			{
				// Check if the VehiclePlateCategory already exists in the database
				// Check if the VehiclePlateCategory already exists in the database
				var existingCategory = await _unitOfWork.VehiclePlateCategoryRepository
					.GetByIdAsync(vehiclePlateCategoryDto.VehiclePlateCategoryId);


				if (existingCategory == null)
				{
					// Map the VehiclePlateCategoryDto to VehiclePlateCategory entity
					var vehiclePlateCategory = _mapper.Map<VehiclePlateCategory>(vehiclePlateCategoryDto);

					// Save the VehiclePlateCategory to the database
					await _unitOfWork.VehiclePlateCategoryRepository.CreateAsync(vehiclePlateCategory);
				}
			}

			// Save the PlateNumberReturn to the database
			await _unitOfWork.PlateNumberReturnRepository.CreateAsync(plateNumberReturn);

			// Commit the transaction
			await _unitOfWork.CommitAsync();

			return new ResultMessageDto() { Message = "Item is created successfully" };
		}



		public async Task<ResultMessageDto> Delete(int id)
		{
			var pnr = await _unitOfWork.PlateNumberReturnRepository.GetByIdAsync(id);

			if (pnr != null)
			{
				await _unitOfWork.PlateNumberReturnRepository.DeleteAsync(pnr);
			}
			return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
		}

		public async Task<ResultMessageDto> Edit(PlateNumberReturnDto dto)
		{
			var pnr = await _unitOfWork.PlateNumberReturnRepository.GetByIdAsync(dto.PlateNumberReturnId);

			if (pnr != null)
			{
				_mapper.Map(dto, pnr);
				await _unitOfWork.PlateNumberReturnRepository.UpdateAsync(pnr);
			}
			return new ResultMessageDto() { Message = "Item is updated successfully", Id = pnr.PlateNumberReturnId };
		}

		public async Task<ApiItemResponse<PlateNumberReturnDto>> GetAll(Pageable pageable)
		{
			var items = await _plateNumberReturnRepository.GetPageable(pageable);

			var apiItemResponse = new ApiItemResponse<PlateNumberReturnDto>
			{
				Data = _mapper.Map<List<PlateNumberReturnDto>>(items.Content),

				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}

		public async Task<IReadOnlyList<PlateNumberReturnDto>> GetList()
		{
			var list = _mapper.Map<List<PlateNumberReturnDto>>(await _unitOfWork.PlateNumberReturnRepository.GetAsync());
			return list;
		}

		public async Task<ApiDetailResponse<PlateNumberReturnDto>> GetById(int id)
		{
			var item = await _unitOfWork.PlateNumberReturnRepository.GetByIdAsync(id);
			var plateIssuance = await _unitOfWork.PlateNumberIssuanceRepository.GetByIdAsync(item.PlateNumberIssuanceId);
			var plateCategory = await _unitOfWork.VehiclePlateCategoryRepository.GetByIdAsync(plateIssuance.VehiclePlateCategoryId);

			var plateNumberReturnDto = _mapper.Map<PlateNumberReturnDto>(item);
			plateNumberReturnDto.VehiclePlateCategory = _mapper.Map<VehiclePlateCategoryDto>(plateCategory);

			var apiItemResponse = new ApiDetailResponse<PlateNumberReturnDto>
			{
				Data = plateNumberReturnDto
			};

			return apiItemResponse;
		}


	}
}
