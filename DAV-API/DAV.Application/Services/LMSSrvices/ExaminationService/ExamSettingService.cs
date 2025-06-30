using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.ApplicantServices;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Domain;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.Examination;


namespace DAV.Application.Services.LMSSrvices.ExamSettinginationService
{
    public class ExamSettingService : IExamSettingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IExamSettingRepository _examSettingRepository;

        public ExamSettingService(IUnitOfWork unitOfWork, IMapper mapper, IExamSettingRepository examSettingRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _examSettingRepository = examSettingRepository;
        }


        public async Task<ResultMessageDto> Create(ExamSettingDto dto)
        {
            var f = _mapper.Map<ExamSetting>(dto);
            await _unitOfWork.ExamSettingRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.ExamSettingRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.ExamSettingRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ExamSettingDto dto)
        {
            var ac = await _unitOfWork.ExamSettingRepository.GetByIdAsync(dto.ExamSettingId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.ExamSettingRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ExamSettingId };
        }

        public async Task<ApiItemResponse<ExamSettingDto>> GetAll(Pageable pageable)
        {

            var items = await _examSettingRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ExamSettingDto>
            {
                Data = _mapper.Map<List<ExamSettingDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<ExamSettingDto>> GetList()
        {
            var list = _mapper.Map<List<ExamSettingDto>>(await _unitOfWork.ExamSettingRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<ExamSettingDto>> GetById(int id)
        {
            var item = await _unitOfWork.ExamSettingRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ExamSettingDto>
            {
                Data = _mapper.Map<ExamSettingDto>(item)
            };

            return apiItemResponse;
        }

        //Task<ApiItemResponse<ExamSettingDto>> IExamSettingService.GetAll(Pageable pageable)
        //{
        //    throw new NotImplementedException();
        //}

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
