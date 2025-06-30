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
    public class ExamSettingCategoryService : IExamSettingCategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IExamSettingCategoryRepository _examSettingCategoryRepository;


        public ExamSettingCategoryService(IUnitOfWork unitOfWork, IMapper mapper, IExamSettingCategoryRepository examSettingCategoryRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _examSettingCategoryRepository = examSettingCategoryRepository;
        }


        public async Task<ResultMessageDto> Create(ExamSettingCategoryDto dto)
        {
            var f = _mapper.Map<ExamSettingCategory>(dto);
            await _unitOfWork.ExamSettingCategoryRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.ExamSettingCategoryRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.ExamSettingCategoryRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ExamSettingCategoryDto dto)
        {
            var ac = await _unitOfWork.ExamSettingCategoryRepository.GetByIdAsync(dto.ExamSettingCategoryId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.ExamSettingCategoryRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ExamSettingCategoryId };
        }

        public async Task<ApiItemResponse<ExamSettingCategoryDto>> GetAll(Pageable pageable)
        {

            var items = await _examSettingCategoryRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ExamSettingCategoryDto>
            {
                Data = _mapper.Map<List<ExamSettingCategoryDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<ExamSettingCategoryDto>> GetList()
        {
            var list = _mapper.Map<List<ExamSettingCategoryDto>>(await _unitOfWork.ExamSettingCategoryRepository.GetAsync());
            return list;
        }

        public async Task<IReadOnlyList<ExamSettingCategoryDto>> GetListByLicenseTypeId(int id)
        {

            var spec = new BaseSpecification<ExamSettingCategory>(u => u.LicenseTypeId == id);
            var list = _mapper.Map<List<ExamSettingCategoryDto>>(await _unitOfWork.ExamSettingCategoryRepository.ListAsync(spec));
            return list;
        }

        public async Task<ApiDetailResponse<ExamSettingCategoryDto>> GetById(int id)
        {
            var item = await _unitOfWork.ExamSettingCategoryRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ExamSettingCategoryDto>
            {
                Data = _mapper.Map<ExamSettingCategoryDto>(item)
            };

            return apiItemResponse;
        }

        //Task<ApiItemResponse<ExamSettingCategoryDto>> IExamSettingCategoryService.GetAll(Pageable pageable)
        //{
        //    throw new NotImplementedException();
        //}
        /*
        public Task<ResultMessageDto> Create(ExamSettingCategoryDto dto)
        {
            throw new NotImplementedException();
        }*/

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
