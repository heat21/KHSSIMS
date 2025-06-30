using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.ApplicantServices;
using DAV.Domain;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Domain.Specifications;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public class ExamDetailService : IExamDetailService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IExamDetailRepository _examDetailRepository;

        public ExamDetailService(IUnitOfWork unitOfWork, IMapper mapper, IExamDetailRepository examDetailRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _examDetailRepository = examDetailRepository;
        }


        public async Task<ResultMessageDto> Create(ExamDetailDto dto)
        {
            var f = _mapper.Map<ExamDetail>(dto);
            await _unitOfWork.ExamDetailRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.ExamDetailRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.ExamDetailRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ExamDetailDto dto)
        {
            var ac = await _unitOfWork.ExamDetailRepository.GetByIdAsync(dto.ExamDetailId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.ExamDetailRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ExamDetailId };
        }

        public async Task<ApiItemResponse<ExamDetailDto>> GetAll(Pageable pageable)
        {

            var items = await _examDetailRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ExamDetailDto>
            {
                Data = _mapper.Map<List<ExamDetailDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<ExamDetailDto>> GetList()
        {
            var list = _mapper.Map<List<ExamDetailDto>>(await _unitOfWork.ExamDetailRepository.GetAsync());
            return list;
        }
        public async Task<IReadOnlyList<ExamDetailDto>> GetListByExamId(int examId)
        {          

            var spec = new BaseSpecification<ExamDetail>(u => u.ExamId ==examId);
            var list = _mapper.Map<List<ExamDetailDto>>(await _unitOfWork.ExamDetailRepository.ListAsync(spec));
            return list;
        }

        public async Task<ApiDetailResponse<ExamDetailDto>> GetById(int id)
        {
            var item = await _unitOfWork.ExamDetailRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ExamDetailDto>
            {
                Data = _mapper.Map<ExamDetailDto>(item)
            };

            return apiItemResponse;
        }

        //Task<ApiItemResponse<ExamDetailDto>> IExamDetailService.GetAll(Pageable pageable)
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
