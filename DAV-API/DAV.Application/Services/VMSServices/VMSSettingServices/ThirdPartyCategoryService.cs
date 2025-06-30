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
    public class ThirdPartyCategoryService : IThirdPartyCategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IThirdPartyCategoryRepository _thridPartyCategoryRepository;

        public ThirdPartyCategoryService(IUnitOfWork unitOfWork, IMapper mapper, IThirdPartyCategoryRepository thridPartyCategoryRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _thridPartyCategoryRepository = thridPartyCategoryRepository;
        }


        public async Task<ResultMessageDto> Create(ThirdPartyCategoryDto dto)
        {
            var f = _mapper.Map<ThirdPartyCategory>(dto);
            await _unitOfWork.ThirdPartyCategoryRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var tc = await _unitOfWork.ThirdPartyCategoryRepository.GetByIdAsync(id);

            if (tc != null)
            {
                await _unitOfWork.ThirdPartyCategoryRepository.DeleteAsync(tc);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ThirdPartyCategoryDto dto)
        {
            var tc = await _unitOfWork.ThirdPartyCategoryRepository.GetByIdAsync(dto.ThirdPartyCategoryId);

            if (tc != null)
            {
                _mapper.Map(dto, tc);
                await _unitOfWork.ThirdPartyCategoryRepository.UpdateAsync(tc);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = tc.ThirdPartyCategoryId };
        }

        public async Task<ApiItemResponse<ThirdPartyCategoryDto>> GetAll(Pageable pageable)
        {

            var items = await _thridPartyCategoryRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ThirdPartyCategoryDto>
            {
                Data = _mapper.Map<List<ThirdPartyCategoryDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<ThirdPartyCategoryDto>> GetList()
        {
            var list = _mapper.Map<List<ThirdPartyCategoryDto>>(await _unitOfWork.ThirdPartyCategoryRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<ThirdPartyCategoryDto>> GetById(int id)
        {
            var item = await _unitOfWork.ThirdPartyCategoryRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ThirdPartyCategoryDto>
            {
                Data = _mapper.Map<ThirdPartyCategoryDto>(item)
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
