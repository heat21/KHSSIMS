using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories.Settings;


namespace DAV.Application.Services.Settings
{
    public class CountryService : ICountryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICountryRepository _countryRepository;

        public CountryService(IUnitOfWork unitOfWork, IMapper mapper, ICountryRepository countryRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _countryRepository = countryRepository;
        }


        public async Task<ResultMessageDto> Create(CountryDto dto)
        {
            var c = _mapper.Map<Country>(dto);
            await _unitOfWork.CountryRepository.CreateAsync(c);

            return new ResultMessageDto() { IsSuccess = true, Message = "Item is created successfully" };
        }
       
        public async Task<ResultMessageDto> Delete(int id)
        {
            var c = await _unitOfWork.CountryRepository.GetByIdAsync(id);

            if (c != null)
            {
                await _unitOfWork.CountryRepository.DeleteAsync(c);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(CountryDto dto)
        {
            var c = await _unitOfWork.CountryRepository.GetByIdAsync(dto.CountryId);

            if (c != null)
            {
                _mapper.Map(dto, c);
                await _unitOfWork.CountryRepository.UpdateAsync(c);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = c.CountryId };
        }

        public async Task<ApiItemResponse<CountryDto>> GetAll(Pageable pageable)
        {

            var items = await _countryRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<CountryDto>
            {
                Data = _mapper.Map<List<CountryDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<CountryDto>> GetList()
        {
            var list = _mapper.Map<List<CountryDto>>(await _unitOfWork.CountryRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<CountryDto>> GetById(int id)
        {
            var item = await _unitOfWork.CountryRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<CountryDto>
            {
                Data = _mapper.Map<CountryDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetCountrys(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetCountrys(language);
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
