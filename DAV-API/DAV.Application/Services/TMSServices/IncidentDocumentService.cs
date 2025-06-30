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
    public class IncidentDocumentService : IIncidentDocumentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        private readonly IIncidentDocumentRepository _incidentDocumentRepository;

        public IncidentDocumentService(IUnitOfWork unitOfWork, IMapper mapper, IIncidentDocumentRepository incidentDocumentRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _incidentDocumentRepository = incidentDocumentRepository;
        }


        public async Task<ResultMessageDto> Create(IncidentDocumentDto dto)
        {
            var f = _mapper.Map<IncidentDocument>(dto);
            await _unitOfWork.IncidentDocumentRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.IncidentDocumentRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.IncidentDocumentRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(IncidentDocumentDto dto)
        {
            var ac = await _unitOfWork.IncidentDocumentRepository.GetByIdAsync(dto.IncidentDocumentId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.IncidentDocumentRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.IncidentDocumentId };
        }

        public async Task<ApiItemResponse<IncidentDocumentDto>> GetAll(Pageable pageable)
        {

            var items = await _incidentDocumentRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<IncidentDocumentDto>
            {
                Data = _mapper.Map<List<IncidentDocumentDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<IncidentDocumentDto>> GetList()
        {
            var list = _mapper.Map<List<IncidentDocumentDto>>(await _unitOfWork.IncidentRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<IncidentDocumentDto>> GetById(int id)
        {
            var item = await _unitOfWork.IncidentDocumentRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<IncidentDocumentDto>
            {
                Data = _mapper.Map<IncidentDocumentDto>(item)
            };

            return apiItemResponse;
        }
    }
}

        /* Task<ApiItemResponse<QuestionDto>> IQuestionService.GetAll(Pageable pageable)
         {
             throw new NotImplementedException();
         }
        
        public ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language)
        {
            try
            {
                var ho = _lookUpRepository.GetAccidentCauses(language);
                var how = _mapper.Map<List<LookUpReadModel>>(ho);
                var apiItemResponse = new ApiDetailResponse<List<LookUpReadModel>>
                {
                    Data = how
                };
                return apiItemResponse;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
    }
}
        */