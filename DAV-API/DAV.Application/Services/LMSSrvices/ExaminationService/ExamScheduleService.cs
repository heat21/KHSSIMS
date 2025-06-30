using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.ApplicantServices;
using DAV.Domain;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.Examination;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public class ExamScheduleService : IExamScheduleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IExamScheduleRepository _examScheduleRepository;

        public ExamScheduleService(IUnitOfWork unitOfWork, IMapper mapper, IExamScheduleRepository examScheduleRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _examScheduleRepository = examScheduleRepository;
        }


        public async Task<ResultMessageDto> Create(ExamScheduleDto dto)
        {
            var f = _mapper.Map<ExamSchedule>(dto);
            await _unitOfWork.ExamScheduleRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.ExamScheduleRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.ExamScheduleRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ExamScheduleDto dto)
        {
            var ac = await _unitOfWork.ExamScheduleRepository.GetByIdAsync(dto.ExamScheduleId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.ExamScheduleRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ExamScheduleId };
        }

        public async Task<ApiItemResponse<ExamScheduleDto>> GetAll(Pageable pageable)
        {

            var items = await _examScheduleRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ExamScheduleDto>
            {
                Data = _mapper.Map<List<ExamScheduleDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<ExamScheduleDto>> GetList()
        {
            var list = await _unitOfWork.ExamScheduleRepository.GetAsync();
            var sortedLists = list.AsQueryable().OrderByDescending(x => x.ExamScheduleId);
            return _mapper.Map<List<ExamScheduleDto>>(sortedLists);
        }

        public async Task<ApiDetailResponse<ExamScheduleDto>> GetById(int id)
        {
            var item = await _unitOfWork.ExamScheduleRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ExamScheduleDto>
            {
                Data = _mapper.Map<ExamScheduleDto>(item)
            };

            return apiItemResponse;
        }

        public async Task<List<ExamScheduleDto>> GetByShiftId(int shiftId)
        {
            var schedules = await _unitOfWork.ExamScheduleRepository.GetAsync();
            var sortedSchedules = schedules.AsQueryable().Where(x => x.ExamShiftId ==shiftId);
            return _mapper.Map<List<ExamScheduleDto>>(sortedSchedules);
        }

        public async Task<List<ExamScheduleDto>> GetByExamPlaceId(int PlaceId)
        {
            var schedules = await _unitOfWork.ExamScheduleRepository.GetAsync();
            var sortedSchedules = schedules.AsQueryable().Where(x => x.ExamPlaceId == PlaceId);
            return _mapper.Map<List<ExamScheduleDto>>(sortedSchedules);
        }
		public async Task<IEnumerable<ExamSchedule>> GetByExamTypeAsync(ExamType examType)
		{
			return await _examScheduleRepository.GetByExamTypeAsync(examType);
		}
        public async Task<List<ExamScheduleDto>> GetFiltered(ExamScheduleSearchDto searchDto)
        {
            // Directly fetch applicants based on the ApplicantId from the searchDto
            var entities = await _examScheduleRepository.GetFilteredAsync(searchDto);

            // Filter by ApplicantId only and sort
            var sortedApplicant = entities/*.Where(x => x.ApplicantId == searchDto.ApplicantId)*/
                                          .OrderByDescending(x => x.ExamScheduleId)
                                          .ToList();

            // Map the filtered list to the DTO
            var applicantDtos = _mapper.Map<List<ExamScheduleDto>>(sortedApplicant);

            return applicantDtos;
        }

    }
    //Task<ApiItemResponse<ExamScheduleDto>> IExamScheduleService.GetAll(Pageable pageable)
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
