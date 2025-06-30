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
    public class PlateSizeService : IPlateSizeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPlateSizeRepository _plateSizeRepository;

        public PlateSizeService(IUnitOfWork unitOfWork, IMapper mapper, IPlateSizeRepository plateSizeRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _plateSizeRepository = plateSizeRepository;
        }


        public async Task<ResultMessageDto> Create(PlateSizeDto dto)
        {
            var f = _mapper.Map<PlateSize>(dto);
            await _unitOfWork.PlateSizeRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ps = await _unitOfWork.PlateSizeRepository.GetByIdAsync(id);

            if (ps != null)
            {
                await _unitOfWork.PlateSizeRepository.DeleteAsync(ps);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(PlateSizeDto dto)
        {
            var ps = await _unitOfWork.PlateSizeRepository.GetByIdAsync(dto.PlateSizeId);

            if (ps != null)
            {
                _mapper.Map(dto, ps);
                await _unitOfWork.PlateSizeRepository.UpdateAsync(ps);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ps.PlateSizeId };
        }

        public async Task<ApiItemResponse<PlateSizeDto>> GetAll(Pageable pageable)
        {

            var items = await _plateSizeRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<PlateSizeDto>
            {
                Data = _mapper.Map<List<PlateSizeDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<PlateSizeDto>> GetList()
        {
            var list = _mapper.Map<List<PlateSizeDto>>(await _unitOfWork.PlateSizeRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<PlateSizeDto>> GetById(int id)
        {
            var item = await _unitOfWork.PlateSizeRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<PlateSizeDto>
            {
                Data = _mapper.Map<PlateSizeDto>(item)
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
