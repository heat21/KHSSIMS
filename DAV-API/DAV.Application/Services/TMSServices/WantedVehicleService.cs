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
    public class WantedVehicleService : IWantedVehicleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        private readonly IWantedVehicleRepository _wantedVehicleRepository;

        public WantedVehicleService(IUnitOfWork unitOfWork, IMapper mapper, IWantedVehicleRepository wantedVehicleRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _wantedVehicleRepository = wantedVehicleRepository;
        }


        public async Task<ResultMessageDto> Create(WantedVehicleDto dto)
        {
            var f = _mapper.Map<WantedVehicle>(dto);
            await _unitOfWork.WantedVehicleRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.WantedVehicleRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.WantedVehicleRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(WantedVehicleDto dto)
        {
            var ac = await _unitOfWork.WantedVehicleRepository.GetByIdAsync(dto.WantedVehicleId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.WantedVehicleRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.WantedVehicleId };
        }

        public async Task<ApiItemResponse<WantedVehicleDto>> GetAll(Pageable pageable)
        {

            var items = await _wantedVehicleRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<WantedVehicleDto>
            {
                Data = _mapper.Map<List<WantedVehicleDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<WantedVehicleDto>> GetList()
        {
            var list = _mapper.Map<List<WantedVehicleDto>>(await _unitOfWork.WantedVehicleRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<WantedVehicleDto>> GetById(int id)
        {
            var item = await _unitOfWork.WantedVehicleRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<WantedVehicleDto>
            {
                Data = _mapper.Map<WantedVehicleDto>(item)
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
