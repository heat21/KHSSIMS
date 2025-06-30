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
    public class DepreciationAdjustmentService : IDepreciationAdjustmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IDepreciationAdjustmentRepository _depreciationAdjustmentRepository;

        public DepreciationAdjustmentService(IUnitOfWork unitOfWork, IMapper mapper, IDepreciationAdjustmentRepository depreciationAdjustmentRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _depreciationAdjustmentRepository = depreciationAdjustmentRepository;
        }


        public async Task<ResultMessageDto> Create(DepreciationAdjustmentDto dto)
        {
            var f = _mapper.Map<DepreciationAdjustment>(dto);
            await _unitOfWork.DepreciationAdjustmentRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var da = await _unitOfWork.DepreciationAdjustmentRepository.GetByIdAsync(id);

            if (da != null)
            {
                await _unitOfWork.DepreciationAdjustmentRepository.DeleteAsync(da);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(DepreciationAdjustmentDto dto)
        {
            var da = await _unitOfWork.DepreciationAdjustmentRepository.GetByIdAsync(dto.DepreciationAdjustmentId);

            if (da != null)
            {
                _mapper.Map(dto, da);
                await _unitOfWork.DepreciationAdjustmentRepository.UpdateAsync(da);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = da.DepreciationAdjustmentId };
        }

        public async Task<ApiItemResponse<DepreciationAdjustmentDto>> GetAll(Pageable pageable)
        {

            var items = await _depreciationAdjustmentRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<DepreciationAdjustmentDto>
            {
                Data = _mapper.Map<List<DepreciationAdjustmentDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<DepreciationAdjustmentDto>> GetList()
        {
            var list = _mapper.Map<List<DepreciationAdjustmentDto>>(await _unitOfWork.DepreciationAdjustmentRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<DepreciationAdjustmentDto>> GetById(int id)
        {
            var item = await _unitOfWork.DepreciationAdjustmentRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<DepreciationAdjustmentDto>
            {
                Data = _mapper.Map<DepreciationAdjustmentDto>(item)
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
