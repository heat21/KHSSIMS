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
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.VMSServices
{
    public class VehicleTransferOutService : IVehicleTransferOutService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IVehicleTransferOutRepository _VehicleTransferOutRepository;

        public VehicleTransferOutService(IUnitOfWork unitOfWork, IMapper mapper, IVehicleTransferOutRepository VehicleTransferOutRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _VehicleTransferOutRepository = VehicleTransferOutRepository;
        }


		public async Task<ResultMessageDto> Create(VehicleTransferOutDto dto)
		{
			try
			{
				var entity = _mapper.Map<VehicleTransferOut>(dto);

				// Log mapped entity
				Console.WriteLine($"Mapped Entity: {JsonConvert.SerializeObject(entity)}");

				await _unitOfWork.VehicleTransferOutRepository.CreateAsync(entity);
				//await _unitOfWork.sav(); // Ensure SaveChanges is called

				return new ResultMessageDto { Message = "Item is created successfully" };
			}
			catch (Exception ex)
			{
				// Log the error for debugging
				Console.WriteLine($"Error saving VehicleTransferOut: {ex.Message}");
				return new ResultMessageDto { Message = "Error saving data", IsSuccess = false };
			}
		}


		public async Task<ResultMessageDto> Delete(int id)
        {
            var vir = await _unitOfWork.VehicleTransferOutRepository.GetByIdAsync(id);

            if (vir != null)
            {
                await _unitOfWork.VehicleTransferOutRepository.DeleteAsync(vir);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(VehicleTransferOutDto dto)
        {
            var vir = await _unitOfWork.VehicleTransferOutRepository.GetByIdAsync(dto.VehicleTransferOutId);

            if (vir != null)
            {
                _mapper.Map(dto, vir);
                await _unitOfWork.VehicleTransferOutRepository.UpdateAsync(vir);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = vir.VehicleTransferOutId };
        }

        public async Task<ApiItemResponse<VehicleTransferOutDto>> GetAll(Pageable pageable)
        {

            var items = await _VehicleTransferOutRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<VehicleTransferOutDto>
            {
                Data = _mapper.Map<List<VehicleTransferOutDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<VehicleTransferOutDto>> GetList()
        {
            var list = _mapper.Map<List<VehicleTransferOutDto>>(await _unitOfWork.VehicleTransferOutRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<VehicleTransferOutDto>> GetById(int id)
        {
            var item = await _unitOfWork.VehicleTransferOutRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<VehicleTransferOutDto>
            {
                Data = _mapper.Map<VehicleTransferOutDto>(item)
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
