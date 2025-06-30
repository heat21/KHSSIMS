using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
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
using DAV.Domain.Models.VMS;

namespace DAV.Application.Services.VMSServices.VMSSettingServices
{
    public class CountryMadeService : ICountryMadeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICountryMadeRepository _CountryMadeRepository;

        public CountryMadeService(IUnitOfWork unitOfWork, IMapper mapper, ICountryMadeRepository CountryMadeRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _CountryMadeRepository = CountryMadeRepository;
        }


        public async Task<ResultMessageDto> Create(CountryMadeDto dto)
        {
            var f = _mapper.Map<CountryMade>(dto);
            await _unitOfWork.CountryMadeRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var cm = await _unitOfWork.CountryMadeRepository.GetByIdAsync(id);

            if (cm != null)
            {
                await _unitOfWork.CountryMadeRepository.DeleteAsync(cm);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(CountryMadeDto dto)
        {
            var cm = await _unitOfWork.CountryMadeRepository.GetByIdAsync(dto.CountryMadeId);

            if (cm != null)
            {
                _mapper.Map(dto, cm);
                await _unitOfWork.CountryMadeRepository.UpdateAsync(cm);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = cm.CountryMadeId };
        }

        public async Task<ApiItemResponse<CountryMadeDto>> GetAll(Pageable pageable)
        {

            var items = await _CountryMadeRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<CountryMadeDto>
            {
                Data = _mapper.Map<List<CountryMadeDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<CountryMadeDto>> GetList()
        {
            var list = _mapper.Map<List<CountryMadeDto>>(await _unitOfWork.CountryMadeRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<CountryMadeDto>> GetById(int id)
        {
            var item = await _unitOfWork.CountryMadeRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<CountryMadeDto>
            {
                Data = _mapper.Map<CountryMadeDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetCountryMades(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetCountryMades(language);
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
