using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Services.ApplicantServices;
using DAV.Domain;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Domain.Models.LMS;
using DAV.Application.Dtos.LMS;
using DAV.Domain.Repositories.LMS;

namespace DAV.Application.Services.LMSSrvices
{
    public class TrainingCenterService : ITrainingCenterService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        private readonly ITrainingCenterRepository _trainingCenterRepository;

        public TrainingCenterService(IUnitOfWork unitOfWork, IMapper mapper, ITrainingCenterRepository trainingCenterRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _trainingCenterRepository = trainingCenterRepository;
        }


        public async Task<ResultMessageDto> Create(TrainingCenterDto dto)
        {
            var f = _mapper.Map<TrainingCenter>(dto);
            await _unitOfWork.TrainingCenterRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.TrainingCenterRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.TrainingCenterRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(TrainingCenterDto dto)
        {
            var ac = await _unitOfWork.TrainingCenterRepository.GetByIdAsync(dto.TrainingCenterId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.TrainingCenterRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.TrainingCenterId };
        }

        public async Task<ApiItemResponse<TrainingCenterDto>> GetAll(Pageable pageable)
        {

            var items = await _trainingCenterRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<TrainingCenterDto>
            {
                Data = _mapper.Map<List<TrainingCenterDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<TrainingCenterDto>> GetList()
        {
            var list = _mapper.Map<List<TrainingCenterDto>>(await _unitOfWork.TrainingCenterRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<TrainingCenterDto>> GetById(int id)
        {
            var item = await _unitOfWork.TrainingCenterRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<TrainingCenterDto>
            {
                Data = _mapper.Map<TrainingCenterDto>(item)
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
