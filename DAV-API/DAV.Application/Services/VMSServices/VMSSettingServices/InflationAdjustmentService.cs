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
    public class InflationAdjustmentService : IInflationAdjustmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IInflationAdjustmentRepository _inflationAdjustmentRepository;

        public InflationAdjustmentService(IUnitOfWork unitOfWork, IMapper mapper, IInflationAdjustmentRepository inflationAdjustmentRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _inflationAdjustmentRepository = inflationAdjustmentRepository;
        }


        public async Task<ResultMessageDto> Create(InflationAdjustmentDto dto)
        {
            var f = _mapper.Map<InflationAdjustment>(dto);
            await _unitOfWork.InflationAdjustmentRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ia = await _unitOfWork.InflationAdjustmentRepository.GetByIdAsync(id);

            if (ia != null)
            {
                await _unitOfWork.InflationAdjustmentRepository.DeleteAsync(ia);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(InflationAdjustmentDto dto)
        {
            var ia = await _unitOfWork.InflationAdjustmentRepository.GetByIdAsync(dto.InflationAdjustmentId);

            if (ia != null)
            {
                _mapper.Map(dto, ia);
                await _unitOfWork.InflationAdjustmentRepository.UpdateAsync(ia);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ia.InflationAdjustmentId };
        }

        public async Task<ApiItemResponse<InflationAdjustmentDto>> GetAll(Pageable pageable)
        {

            var items = await _inflationAdjustmentRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<InflationAdjustmentDto>
            {
                Data = _mapper.Map<List<InflationAdjustmentDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<InflationAdjustmentDto>> GetList()
        {
            var list = _mapper.Map<List<InflationAdjustmentDto>>(await _unitOfWork.InflationAdjustmentRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<InflationAdjustmentDto>> GetById(int id)
        {
            var item = await _unitOfWork.InflationAdjustmentRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<InflationAdjustmentDto>
            {
                Data = _mapper.Map<InflationAdjustmentDto>(item)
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
