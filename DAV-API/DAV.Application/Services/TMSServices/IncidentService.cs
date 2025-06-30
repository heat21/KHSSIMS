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
    public class IncidentService : IIncidentIncidentDocumentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        private readonly IIncidentRepository _incidentRepository;

        public IncidentService(IUnitOfWork unitOfWork, IMapper mapper, IIncidentRepository incidentRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _incidentRepository = incidentRepository;
        }


        public async Task<ResultMessageDto> Create(IncidentDto dto)
        {
            var f = _mapper.Map<Incident>(dto);
            await _unitOfWork.IncidentRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.IncidentRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.IncidentRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(IncidentDto dto)
        {
            var ac = await _unitOfWork.IncidentRepository.GetByIdAsync(dto.IncidentId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.IncidentRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.IncidentId };
        }

        public async Task<ApiItemResponse<IncidentDto>> GetAll(Pageable pageable)
        {

            var items = await _incidentRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<IncidentDto>
            {
                Data = _mapper.Map<List<IncidentDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<IncidentDto>> GetList()
        {
            var list = _mapper.Map<List<IncidentDto>>(await _unitOfWork.IncidentRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<IncidentDto>> GetById(int id)
        {
            var item = await _unitOfWork.IncidentRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<IncidentDto>
            {
                Data = _mapper.Map<IncidentDto>(item)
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
