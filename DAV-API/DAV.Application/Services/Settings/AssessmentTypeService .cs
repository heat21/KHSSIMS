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
    public class AssessmentTypeService : IAssessmentTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAssessmentTypeRepository _AssessmentTypeRepository;

        public AssessmentTypeService(IUnitOfWork unitOfWork, IMapper mapper, IAssessmentTypeRepository assessmentTypeRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _AssessmentTypeRepository = assessmentTypeRepository;
        }


        public async Task<ResultMessageDto> Create(AssessmentTypeDto dto)
        {
            var c = _mapper.Map<AssessmentType>(dto);
            await _unitOfWork.AssessmentTypeRepository.CreateAsync(c);

            return new ResultMessageDto() { IsSuccess = true, Message = "Item is created successfully" };
        }
       
        public async Task<ResultMessageDto> Delete(int id)
        {
            var c = await _unitOfWork.AssessmentTypeRepository.GetByIdAsync(id);

            if (c != null)
            {
                await _unitOfWork.AssessmentTypeRepository.DeleteAsync(c);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(AssessmentTypeDto dto)
        {
            var c = await _unitOfWork.AssessmentTypeRepository.GetByIdAsync(dto.AssessmentTypeId);

            if (c != null)
            {
                _mapper.Map(dto, c);
                await _unitOfWork.AssessmentTypeRepository.UpdateAsync(c);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = c.AssessmentTypeId };
        }

        public async Task<ApiItemResponse<AssessmentTypeDto>> GetAll(Pageable pageable)
        {

            var items = await _AssessmentTypeRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<AssessmentTypeDto>
            {
                Data = _mapper.Map<List<AssessmentTypeDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<AssessmentTypeDto>> GetList()
        {
            var list = _mapper.Map<List<AssessmentTypeDto>>(await _unitOfWork.AssessmentTypeRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<AssessmentTypeDto>> GetById(int id)
        {
            var item = await _unitOfWork.AssessmentTypeRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<AssessmentTypeDto>
            {
                Data = _mapper.Map<AssessmentTypeDto>(item)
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
