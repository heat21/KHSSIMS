using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Domain;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Application.Dtos.TMS;
using DAV.Domain.Repositories.TMS;
using DAV.Domain.Models.TMS;

namespace DAV.Application.Services.TMSServices
{
    public class WantedDriverService : IWantedDriverService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        private readonly IWantedDriverRepository _wantedDriverRepository;

        public WantedDriverService(IUnitOfWork unitOfWork, IMapper mapper, IWantedDriverRepository wantedDriverRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _wantedDriverRepository = wantedDriverRepository;
        }


        public async Task<ResultMessageDto> Create(WantedDriverDto dto)
        {
            var f = _mapper.Map<WantedDriver>(dto);
            await _unitOfWork.WantedDriverRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.WantedDriverRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.WantedDriverRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(WantedDriverDto dto)
        {
            var ac = await _unitOfWork.WantedDriverRepository.GetByIdAsync(dto.WantedDriverId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.WantedDriverRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.WantedDriverId };
        }

        public async Task<ApiItemResponse<WantedDriverDto>> GetAll(Pageable pageable)
        {

            var items = await _wantedDriverRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<WantedDriverDto>
            {
                Data = _mapper.Map<List<WantedDriverDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<WantedDriverDto>> GetList()
        {
            var list = _mapper.Map<List<WantedDriverDto>>(await _unitOfWork.WantedDriverRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<WantedDriverDto>> GetById(int id)
        {
            var item = await _unitOfWork.WantedDriverRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<WantedDriverDto>
            {
                Data = _mapper.Map<WantedDriverDto>(item)
            };

            return apiItemResponse;
        }

        /* Task<ApiItemResponse<QuestionDto>> IQuestionService.GetAll(Pageable pageable)
         {
             throw new NotImplementedException();
         }
        */
        //public ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetAccidentCauses(language);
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
